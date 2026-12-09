using Microsoft.Extensions.DependencyInjection;
using PCL.Core.App;
using PCL.Views.Pages.Setup;
using PCL.Views.Pages.Tools;
using PCL.Views.Shell;
using static PCL.Navigation.PageDescriptorFactory;

namespace PCL.Navigation.Catalog;

/// <summary>
/// “工具”标签页。按用户要求，工具页现承载游戏/启动器设置；
/// 原设置页的“关于”类页面与工具箱已移到“设置”标签页。
/// </summary>
public sealed class ToolsPageModule : IPageModule
{
    private static SubPageDescriptor[] ToolsSubPages { get; } =
    [
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsLaunch,
            "Setup.Left.Item.Launch",
            "lucide/rocket",
            "game",
            0,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupLaunch>(sp),
            () => !Config.Preference.Hide.SetupLaunch,
            reset: "Setup.Left.Reset.Launch.Message"),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsJava,
            "Setup.Left.Item.Java",
            "lucide/coffee",
            "game",
            1,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupJava>(sp),
            () => !Config.Preference.Hide.SetupJava,
            true),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsGameManage,
            "Setup.Left.Item.GameManage",
            "lucide/book-marked",
            "game",
            2,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupGameManage>(sp),
            () => !Config.Preference.Hide.SetupGameManage,
            reset: "Setup.Left.Reset.GameManage.Message"),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsGameLink,
            "Setup.Left.Item.GameLink",
            "lucide/bubbles",
            "tools",
            3,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupGameLink>(sp),
            () => !Config.Preference.Hide.SetupGameLink,
            reset: "Setup.Left.Reset.GameLink.Message"),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsLobby,
            "Setup.Left.Item.Lobby",
            "lucide/link-2",
            "tools",
            4,
            (sp, _) => ActivatorUtilities.CreateInstance<PageToolsGameLink>(sp),
            () => true),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsUi,
            "Setup.Left.Item.Ui",
            "lucide/palette",
            "launcher",
            5,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupUI>(sp),
            () => !Config.Preference.Hide.SetupUi,
            reset: "Setup.Left.Reset.Ui.Message"),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsLauncherLanguage,
            "Setup.Language.Title",
            "lucide/earth",
            "launcher",
            6,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupLauncherLanguage>(sp),
            () => !Config.Preference.Hide.SetupLauncherLanguage,
            reset: "Setup.Left.Reset.Language.Message"),
        Sub(
            PageIds.Tools,
            SubPageIds.ToolsLauncherMisc,
            "Setup.Left.Item.Misc",
            "lucide/monitor-cog",
            "launcher",
            7,
            (sp, _) => ActivatorUtilities.CreateInstance<PageSetupLauncherMisc>(sp),
            () => !Config.Preference.Hide.SetupLauncherMisc,
            reset: "Setup.Left.Reset.Misc.Message")
    ];

    public IReadOnlyList<PageDescriptor> Pages { get; } =
    [
        new(
            PageIds.Tools,
            "Main.Tab.Tools",
            "lucide/wrench",
            MainTab.Tools,
            150d,
            SubPageIds.ToolsLaunch,
            [
                new PageGroupDescriptor("game", "Setup.Left.Category.Game", 0),
                new PageGroupDescriptor("tools", "Setup.Left.Category.Tools", 1),
                new PageGroupDescriptor("launcher", "Setup.Left.Category.Launcher", 2)
            ],
            ToolsSubPages,
            (sp, descriptor) => ActivatorUtilities.CreateInstance<ToolsPageHost>(sp, descriptor))
    ];

    public IReadOnlyList<MainTabDescriptor> MainTabs { get; } =
    [
        new(
            MainTab.Tools,
            PageIds.Tools,
            "Main.Tab.Tools",
            "lucide/wrench",
            2)
        {
            IsVisible = () => HiddenFeatureState.ForceShow
                || !Config.Preference.Hide.PageTools
        }
    ];
}
