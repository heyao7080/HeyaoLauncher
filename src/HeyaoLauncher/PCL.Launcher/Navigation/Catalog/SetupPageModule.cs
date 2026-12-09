using Microsoft.Extensions.DependencyInjection;
using PCL.Core.App;
using PCL.Views.Pages.Setup;
using PCL.Views.Pages.Tools;
using PCL.Views.Shell;
using static PCL.Navigation.PageDescriptorFactory;

namespace PCL.Navigation.Catalog;

/// <summary>
/// “设置”标签页。按用户要求与工具页整体互换：现承载工具箱与“关于”类页面。
/// </summary>
public sealed class SetupPageModule : IPageModule
{
    private static SubPageDescriptor[] SetupSubPages { get; } =
    [
        Sub(
            PageIds.Setup,
            SubPageIds.SetupTest,
            "Tools.Left.Utilities.Title",
            "lucide/tool-case",
            "utilities",
            0,
            (sp, _) => ActivatorUtilities.CreateInstance<PageToolsTest>(sp),
            () => !Config.Preference.Hide.ToolsTest),
        Sub(
            PageIds.Setup,
            SubPageIds.SetupAbout,
            "Setup.Left.Item.About",
            "lucide/info",
            "about",
            1,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupAbout>(sp),
            () => !Config.Preference.Hide.SetupAbout),
        Sub(
            PageIds.Setup,
            SubPageIds.SetupUpdate,
            "Setup.Left.Item.Update",
            "lucide/refresh-cw",
            "about",
            2,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupUpdate>(sp),
            () => !Config.Preference.Hide.SetupUpdate),
        Sub(
            PageIds.Setup,
            SubPageIds.SetupFeedback,
            "Setup.Left.Item.Feedback",
            "lucide/message-circle",
            "about",
            3,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupFeedback>(sp),
            () => !Config.Preference.Hide.SetupFeedback,
            true),
        Sub(
            PageIds.Setup,
            SubPageIds.SetupLog,
            "Setup.Left.Item.Log",
            "lucide/scroll-text",
            "about",
            4,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupLog>(sp),
            () => !Config.Preference.Hide.SetupLog)
    ];

    public IReadOnlyList<PageDescriptor> Pages { get; } =
    [
        new(
            PageIds.Setup,
            "Main.Tab.Settings",
            "lucide/settings",
            MainTab.Setup,
            152d,
            SubPageIds.SetupTest,
            [
                new PageGroupDescriptor("utilities", "Tools.Left.Utilities", 0),
                new PageGroupDescriptor("about", "Setup.Left.Category.About", 1)
            ],
            SetupSubPages,
            (sp, descriptor) => ActivatorUtilities.CreateInstance<PageSetupHost>(sp, descriptor))
    ];

    public IReadOnlyList<MainTabDescriptor> MainTabs { get; } =
    [
        new(
            MainTab.Setup,
            PageIds.Setup,
            "Main.Tab.Settings",
            "lucide/settings",
            3,
            1.1d)
        {
            IsVisible = () => HiddenFeatureState.ForceShow
                || !Config.Preference.Hide.PageSetup
        }
    ];
}
