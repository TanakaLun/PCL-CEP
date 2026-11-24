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
        // [本地修改] 已禁用区域功能限制：不再读取系统区域信号，所有功能一律放行。
        // 恢复上游行为：git checkout origin/dev -- "PCL.Launcher/UI/Bridges/RestrictedFeaturesBridge.cs"
        return new RegionAssessment(RegionClassification.Other, "local-disabled");
    }
}