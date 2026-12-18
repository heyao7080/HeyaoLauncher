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

    /// <summary>
    /// 本次运行中是否已经确认过 AppID 尚未获 Mojang 批准（403 Invalid app registration）。
    /// 置位后，后续的启动/登录不再重复走设备码登录流程与浏览器，直接给出明确提示；重启启动器可重新尝试。
    /// </summary>
    public static bool AppIdNotApproved { get; set; }
}
