using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using PCL.Core.IO.Net.Http;
using PCL.Core.Minecraft.IdentityModel;
using PCL.Core.Minecraft.Profile.Authentication.Utils.Models;
using PCL.Core.Minecraft.Profile.Models;

namespace PCL.Core.Minecraft.Profile.Authentication.Utils;

public static class MojangUtils
{
    #region "API 定义"

    private const string MojangAuthenticateEndpoint = "https://api.minecraftservices.com/authentication/login_with_xbox";
    private const string LicenseEndpoint = "https://api.minecraftservices.com/entitlements/mcstore";
    private const string ProfileEndpont = "https://api.minecraftservices.com/minecraft/profile";

    #endregion

    /// <summary>
    /// 发送一次登录请求
    /// </summary>
    /// <param name="xstsToken">XSTS 令牌</param>
    /// <param name="userHash">Xbox User Hash</param>
    /// <returns><see cref="MojangResponse"/></returns>
    public static async Task<MojangResponse?> AuthenticateAsync(string xstsToken, string userHash, CancellationToken token)
    {
        using var response = await HttpRequest.CreatePost(MojangAuthenticateEndpoint)
            .WithContent(new StringContent(
                JsonSerializer.Serialize(new MojangIdentityToken
                {
                    IdentityToken = $"XBL3.0 x={userHash};{xstsToken}"
                }
                ), Encoding.UTF8, "application/json")
            ).SendAsync(cancellationToken: token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var failure = await ReadFailureAsync(response, "login_with_xbox", token).ConfigureAwait(false);
            if ((int)response.StatusCode == 403
                && failure.Body.Contains("Invalid app registration", StringComparison.OrdinalIgnoreCase))
            {
                PCL.Core.App.CompliancePolicy.AppIdNotApproved = true;
                throw new IdentityModelAuthenticationException(
                    "minecraft_app_not_approved",
                    "当前 AppID 尚未获 Mojang 批准，正版登录暂不可用。" + Environment.NewLine + failure.Description);
            }
            throw new IdentityModelAuthenticationException(
                $"minecraft_login_{(int)response.StatusCode}",
                failure.Description);
        }

        return await response.AsJsonAsync<MojangResponse>(cancellationToken: token).ConfigureAwait(false);
    }

    /// <summary>
    /// 把失败响应的状态码与正文拼成便于定位的说明，并同时返回原始正文用于识别错误类型。
    /// </summary>
    private static async Task<(string Body, string Description)> ReadFailureAsync(
        HttpResponseMessage response,
        string operation,
        CancellationToken token)
    {
        string body;
        try
        {
            body = await response.AsStringAsync(token).ConfigureAwait(false);
        }
        catch
        {
            body = string.Empty;
        }

        body = body.Trim();
        var clipped = body.Length > 800 ? body[..800] + "…" : body;
        return (
            body,
            $"{operation} 返回 {(int)response.StatusCode} {response.StatusCode}：{(clipped.Length == 0 ? "<空>" : clipped)}");
    }

    /// <summary>
    /// 检查玩家是否持有许可
    /// </summary>
    /// <param name="profile"><see cref="SafeProfile"/></param>
    /// <returns>如果没有有效许可，返回 false</returns>
    public static async Task<bool> CheckLicenseAsync(SafeProfile profile, CancellationToken token)
    {
        using var response = await HttpRequest.Create(LicenseEndpoint)
            .WithAuthentication(profile.TokenType, profile.AccessToken)
            .SendAsync(cancellationToken: token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new IdentityModelAuthenticationException(
                $"minecraft_license_{(int)response.StatusCode}",
                (await ReadFailureAsync(response, "entitlements/mcstore", token).ConfigureAwait(false)).Description);
        var result = await response.AsJsonAsync<JsonObject>(cancellationToken: token).ConfigureAwait(false);
        return result?["items"] is JsonArray items && items.Any(item =>
            item?["name"]?.ToString() is "product_minecraft" or "game_minecraft");
    }
    /// <summary>
    /// 获取玩家的完整档案
    /// </summary>
    /// <returns>档案信息</returns>
    public static async Task<MojangProfile> GetProfileAsync(SafeProfile profile, CancellationToken token)
    {
        using var response = await HttpRequest.Create(ProfileEndpont)
            .WithAuthentication(profile.TokenType, profile.AccessToken)
            .SendAsync(cancellationToken: token).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new IdentityModelAuthenticationException("profile_not_created",
                "The Microsoft account has not created a Minecraft Java profile yet.");
        response.EnsureSuccessStatusCode();
        return await response.AsJsonAsync<MojangProfile>(cancellationToken: token).ConfigureAwait(false)
               ?? throw new InvalidOperationException("Minecraft profile response was empty.");
    }
}
