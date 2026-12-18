using PCL.Core.Minecraft.Profile.Models;

namespace PCL.Core.App;

/// <summary>
/// 合规模式开关（Mojang AppID 审核的精简形态）。
/// 1.0.6/1.0.7 用过；1.0.8 曾短暂关闭；自 **1.0.9** 起重新开启（审核版），同时另在本地编译个人版（关闭此开关，
/// 含离线验证 / 第三方验证与地区解锁），两者共用同一个 AppID。开启后只允许微软正版验证、禁用离线与第三方验证、
/// 并恢复上游地区限制。
/// </summary>
public static class CompliancePolicy
{
    /// <summary>true 时只接受 <see cref="ProfileType.Microsoft" /> 一种验证方式（1.0.9 审核版）；本地个人版编译时临时置 false。</summary>
    public static readonly bool MicrosoftOnly = true;

    public static bool IsProfileAlowed(ProfileType type) =>
        !MicrosoftOnly || type == ProfileType.Microsoft;

    /// <summary>
    /// 本次运行中是否已经确认过 AppID 尚未获 Mojang 批准（403 Invalid app registration）。
    /// 置位后，后续的启动/登录不再重复走设备码登录流程与浏览器，直接给出明确提示；重启启动器可重新尝试。
    /// </summary>
    public static bool AppIdNotApproved { get; set; }
}
