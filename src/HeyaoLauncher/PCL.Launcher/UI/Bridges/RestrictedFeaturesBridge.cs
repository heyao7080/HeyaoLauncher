using PCL.Core.App.Localization;
using PCL.Core.App.Region;
using PCL.Core.UI.Hints;

namespace PCL.UI.Bridges;

/// <summary>区域限制功能：判定交给 RegionPolicy，命中限制时提示并拒绝调用。</summary>
public sealed class RestrictedFeaturesBridge : IRestrictedFeatures
{
    public bool IsRestricted => _Assess().IsRestricted;

    public bool Check(string feature)
    {
        var assessment = _Assess();
        if (!assessment.IsRestricted) return true;

        LauncherCommon.Log($"[RegionPolicy] 已阻止功能 {feature}，判定原因：{assessment.Reason}");
        HintService.Show(
            Hints.Error(
                Lang.Text(
                    assessment.Classification == RegionClassification.Unknown
                        ? "Region.Feature.Unknown"
                        : "Region.Feature.Restricted")));
        return false;
    }

    public void ThrowIfRestricted(string feature)
    {
        if (!Check(feature)) throw new CancelledException();
    }

    private static RegionAssessment _Assess()
    {
        // 合规模式：恢复上游地区限制判定（时区 + 系统地区均为中国大陆时，阻止版本下载 / 补全 / 整合包安装）。
        return RegionPolicy.Evaluate(RegionPolicy.ReadWindowsSignals());
    }
}