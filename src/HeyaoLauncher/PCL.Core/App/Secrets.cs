using PCL.Core.Utils.Exts;
using PCL.Core.Utils.OS;

namespace PCL.Core.App;

// ReSharper disable InconsistentNaming
public static class Secrets
{
    // 本仓库不包含任何客户端密钥。构建时请通过环境变量注入：
    //   PCL_MS_CLIENT_ID、PCL_CURSEFORGE_API_KEY、PCL_NAID_CLIENT_ID、PCL_NAID_CLIENT_SECRET、
    //   PCL_LINK_SERVER_ROOT
    // 未注入时相关功能（微软登录、CurseForge 源、Natayark 登录）会提示未配置，其余功能不受影响。

    private static string _Resolve(string key, string fallback)
    {
        var value = EnvironmentInterop.GetSecret(key);
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }

    /// <summary>
    /// 微软 OAuth 的 Client ID
    /// </summary>
    public static string MSOAuthClientId { get; } =
        _Resolve("MS_CLIENT_ID", "");

    /// <summary>
    /// CurseForge API 的 Client ID
    /// </summary>
    public static string CurseForgeAPIKey { get; } =
        _Resolve("CURSEFORGE_API_KEY", "");

    /// <summary>
    /// 遥测密钥（本项目不启用遥测，保持为空）
    /// </summary>
    public static string TelemetryKey { get; } =
        EnvironmentInterop.GetSecret("TELEMETRY_KEY", readEnvDebugOnly: true).ReplaceNullOrEmpty();

    /// <summary>
    /// Natayark ID OAuth 的 Client ID
    /// </summary>
    public static string NatayarkClientId { get; } = _Resolve("NAID_CLIENT_ID", "");

    /// <summary>
    /// Natayark ID OAuth 的 Client Secret
    /// </summary>
    public static string NatayarkClientSecret { get; } = _Resolve("NAID_CLIENT_SECRET", "");

    /// <summary>
    /// 联机根服务器
    /// </summary>
    public static string[] LinkServers { get; } =
        _Resolve(
                "LINK_SERVER_ROOT",
                "https://staticassets.naids.com/resources/pclce|https://s3.pysio.online/pcl2-ce")
            .Split("|");

    /// <summary>
    /// 当前版本的 Git 提交 SHA
    /// </summary>
    public static string CommitHash { get; } =
        EnvironmentInterop.GetSecret("GITHUB_SHA", readEnvDebugOnly: true).ReplaceNullOrEmpty();
}
