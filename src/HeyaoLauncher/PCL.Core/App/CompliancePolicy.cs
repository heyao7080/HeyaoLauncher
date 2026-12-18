using PCL.Core.Minecraft.Profile.Models;

namespace PCL.Core.App;

/// <summary>
/// 合规模式开关（曾用于 1.0.6 / 1.0.7 的 Mojang AppID 审核精简形态）。
/// 由于 AppID 申请未通过且个人使用需要离线验证 / 第三方验证（LittleSkin）与地区限制解除，
/// 自 1.0.8 起关闭（<see cref="MicrosoftOnly" /> = false）：所有验证方式与原有个人构建行为恢复，不再申请 AppID。
/// 打开后则只允许微软正版验证、禁用离线与第三方验证、并恢复上游地区限制。
/// </summary>
public static class CompliancePolicy
{
    /// <summary>true 时只接受 <see cref="ProfileType.Microsoft" /> 一种验证方式（1.0.6/1.0.7 行为）；1.0.8 起为 false。</summary>
    public static readonly bool MicrosoftOnly = false;

    public static bool IsProfileAlowed(ProfileType type) =>
        !MicrosoftOnly || type == ProfileType.Microsoft;

    /// <summary>
    /// 本次运行中是否已经确认过 AppID 尚未获 Mojang 批准（403 Invalid app registration）。
    /// 置位后，后续的启动/登录不再重复走设备码登录流程与浏览器，直接给出明确提示；重启启动器可重新尝试。
    /// </summary>
    public static bool AppIdNotApproved { get; set; }
}
