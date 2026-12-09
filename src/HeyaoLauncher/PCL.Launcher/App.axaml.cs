using Avalonia;
using Avalonia.Logging;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using PCL.Core.App.IoC;
using PCL.Core.App.Localization;
using PCL.Core.UI;
using PCL.UI.Controls;
using PCL.UI.Controls.Behaviors;
using PCL.UI.Diagnostics;
using PCL.UI.Theming;
using PCL.Views.Shell;

namespace PCL;

public class App : Application
{
    public override void Initialize()
    {
#if DEBUG
        Logger.Sink = new BindingLogSink();
#endif
        AvaloniaXamlLoader.Load(this);
        LaunchFonts.InstallGlobalFont();
        LocalizationService.LanguageChanged += LaunchFonts.InstallGlobalFont;
        Lifecycle.When(
            LifecycleState.WindowCreated,
            () =>
            {
                if (Lifecycle.CurrentApplication?.MainWindow is IAvaloniaWindowHost window)
                    PlatformStartup.Shell.OnWindowCreated(window.Window);
            });
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ThemeCoordinator.Install();
        Tooltip.Enable();
        ClipboardInterceptor.Enable();
        PlatformStartup.Shell.OnFrameworkInitialized(this);

        // 主窗体构造会同步占用 UI 线程数秒，先显示启动画面，并把主窗体初始化推迟到
        // 渲染循环跑起来之后，保证 Logo 的首帧真的画出来而不是被阻塞在队列里。
        // 生命周期进入 WindowCreated 后由 SplashScreen 自行与主窗体交叉淡出。
        var host = Lifecycle.CurrentApplication as IAvaloniaApplicationHost;
        base.OnFrameworkInitializationCompleted();
        // 窗口必须在消息循环启动后显示才会被 Avalonia 正常渲染，因此这里排队到循环第一轮。
        Dispatcher.UIThread.Post(SplashScreen.Show, DispatcherPriority.Send);
        if (host is not null)
            DispatcherTimer.RunOnce(() => host.Attach(this), SplashScreen.MainWindowDelay);
    }
}