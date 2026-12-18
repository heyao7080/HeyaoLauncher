using PCL.Core.Minecraft.Profile.Models;

namespace PCL.Core.App;

/// <summary>
/// 合规模式（面向 Mojang AppID 审核的精简形态）。
/// 开启后：只允许微软正版验证（必须完成 Microsoft OAuth 登录并通过 Minecraft 所有权校验才能启动游戏），
/// 禁用离线验证（本地用户名）与第三方验证（authlib-injector / Yggdrasil Connect），
/// 也不再解除地区限制。未通过微软身份验证的档案不会出现在档案列表里，也无法用于启动。
/// </summary>
public static class CompliancePolicy
{
    /// <summary>开启后只接受 <see cref="ProfileType.Microsoft" /> 一种验证方式。</summary>
    public static readonly bool MicrosoftOnly = true;

    public static bool IsProfileAlowed(ProfileType type) =>
        !MicrosoftOnly || type == ProfileType.Microsoft;
}
