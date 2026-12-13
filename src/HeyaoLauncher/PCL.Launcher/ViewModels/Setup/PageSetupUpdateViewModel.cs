using CommunityToolkit.Mvvm.ComponentModel;
using PCL.Core.App;
using PCL.Core.App.Localization;
using PCL.Core.Utils;
using PCL.Core.ViewModel;
using PCL.Text;

namespace PCL;

/// <summary>
/// 设置页面中「更新」页的视图模型。
/// 个人构建不连接上游更新服务器，也没有可替换的程序文件，所以这里不提供检查 / 安装，
/// 只展示当前版本，并提示到发布页手动下载新版本。
/// </summary>
public partial class PageSetupUpdateViewModel : ViewModelBase
{
    /// <summary>本仓库的发布页；`/releases/latest` 永远指向最新一版。</summary>
    public const string ReleasesUrl = "https://github.com/heyao7080/HeyaoLauncher/releases/latest";

    [ObservableProperty] public partial string CurrentVersionText { get; set; } = string.Empty;

    /// <summary>固定提示：当前平台暂不支持应用内安装更新，请前往发布页手动下载。</summary>
    public string StatusText => Lang.Text("Update.ManualDownloadRequired");

    public void Reload()
    {
        CurrentVersionText = "Heyao Launcher " + VersionNameFormat(LauncherCommon.VersionBaseName);
    }

    public static void OpenReleasesPage()
    {
        Basics.OpenPath(ReleasesUrl);
    }

    public static string VersionNameFormat(string str)
    {
        str = str.Replace("v", "");
        if (!str.Contains('-'))
            return str;
        var add = str.AfterLast("-");
        str = str.BeforeLast("-");
        return $"{str} {add.Replace(".", " ").Replace("beta", "Beta").Replace("rc", "RC")}";
    }
}
