using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using PCL.Core.App;
using PCL.Core.Logging;

namespace PCL.Views.Shell;

/// <summary>
/// 启动画面窗口：在主窗体准备完成前展示品牌 Logo、名称与版本号，避免启动期间出现空白期。
/// 由 <see cref="SplashScreen" /> 统一创建与关闭，不参与主窗体导航与弹窗栈。
/// </summary>
public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
        // 无边框圆角卡片需要逐像素透明，与主窗体保持一致的呈现方式。
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        TransparencyBackgroundFallback = Brushes.Transparent;
        ShowVersion();
    }

    private void ShowVersion()
    {
        try
        {
            var name = Basics.Metadata.Name;
            if (!string.IsNullOrWhiteSpace(name))
                Title = name;
            VersionText.Text = $"v{Basics.VersionName}";
        }
        catch (Exception ex)
        {
            LogWrapper.Warn("UI", $"读取启动画面版本信息失败：{ex.Message}");
        }
    }
}
