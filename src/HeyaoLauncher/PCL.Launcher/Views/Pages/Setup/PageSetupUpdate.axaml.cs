using PCL.Navigation;
using PCL.UI.Controls;

namespace PCL.Views.Pages.Setup;

/// <summary>
/// 更新设置页。个人构建不连接上游更新服务器，也没有可替换的程序文件，因此这里只展示当前版本，
/// 并提示到发布页手动下载新版本；检查 / 安装逻辑由 <see cref="PageSetupUpdateViewModel" /> 持有。
/// </summary>
public partial class PageSetupUpdate : MyPageRight
{
    private bool _loaded;

    public PageSetupUpdate()
    {
        InitializeComponent();
        Current = this;
        PanScroll = PanBack;
        DataContext = ViewModel;

        BtnOpenDownload.Click += (_, _) => PageSetupUpdateViewModel.OpenReleasesPage();
        Loaded += (_, _) =>
        {
            if (_loaded) return;
            _loaded = true;
            ViewModel.Reload();
        };
    }

    public static PageSetupUpdate? Current { get; private set; }

    public PageSetupUpdateViewModel ViewModel { get; } = new();

    public override void OnNavigatedTo(PageParameter? parameter)
    {
        PanBack.ScrollToHome();
        ViewModel.Reload();
    }

    public override void OnNavigatedFrom()
    {
    }
}
