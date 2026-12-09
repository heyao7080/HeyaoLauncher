using System.Diagnostics;
using Avalonia.Threading;
using PCL.Core.App.IoC;
using PCL.Core.Logging;
using PCL.Core.UI.Animation.Core;

namespace PCL.Views.Shell;

/// <summary>
/// 启动画面控制：在 Avalonia 初始化完成、主窗体尚未创建时显示 <see cref="SplashWindow" />。
/// 界面层会把主窗体初始化延后 <see cref="MainWindowDelay" />，让渲染循环先把 Logo 的首帧画出来；
/// 主窗体进入 <see cref="LifecycleState.WindowCreated" /> 后与主窗体的进场动画交叉淡出。
/// </summary>
public static class SplashScreen
{
    /// <summary>显示启动画面后，延迟多久再开始构造主窗体（留出首帧渲染时间）。</summary>
    public static readonly TimeSpan MainWindowDelay = TimeSpan.FromMilliseconds(180);

    /// <summary>启动画面至少停留的时间，避免快速启动时一闪而过。</summary>
    private static readonly TimeSpan MinimumVisible = TimeSpan.FromMilliseconds(500);

    /// <summary>主窗体开始进场后再淡出启动画面，形成交叉过渡。</summary>
    private static readonly TimeSpan CrossFadeDelay = TimeSpan.FromMilliseconds(140);

    private static readonly TimeSpan CrossFadeDuration = TimeSpan.FromMilliseconds(180);

    /// <summary>主窗体迟迟未创建时的兜底关闭时间。</summary>
    private static readonly TimeSpan FallbackTimeout = TimeSpan.FromSeconds(40);

    private static SplashWindow? _window;
    private static Stopwatch? _visibleSince;
    private static IDisposable? _fallbackTimer;
    private static bool _closeRequested;

    /// <summary>当前启动画面窗口，未显示时为 <c>null</c>。</summary>
    public static SplashWindow? Window => _window;

    /// <summary>显示启动画面。必须在 UI 线程调用，且只会在主窗体创建前执行一次。</summary>
    public static void Show()
    {
        if (_window is not null) return;

        try
        {
            var window = new SplashWindow();
            _window = window;
            _visibleSince = Stopwatch.StartNew();
            window.Show();
            LogWrapper.Debug("UI", "启动画面已显示");
        }
        catch (Exception ex)
        {
            LogWrapper.Warn(ex, "UI", "显示启动画面失败，跳过启动画面");
            _window = null;
        }

        Lifecycle.When(
            LifecycleState.WindowCreated,
            () => Dispatcher.UIThread.Post(RequestClose, DispatcherPriority.Background));
        _fallbackTimer = DispatcherTimer.RunOnce(
            () =>
            {
                if (_window is null) return;
                LogWrapper.Debug("UI", "等待主窗体超时，直接关闭启动画面");
                Dispatcher.UIThread.Post(RequestClose, DispatcherPriority.Background);
            },
            FallbackTimeout);
    }

    private static void RequestClose()
    {
        if (_window is null || _closeRequested) return;
        _closeRequested = true;
        _fallbackTimer?.Dispose();
        _fallbackTimer = null;

        var elapsed = _visibleSince?.Elapsed ?? MinimumVisible;
        var delay = MinimumVisible - elapsed;
        if (delay < CrossFadeDelay) delay = CrossFadeDelay;

        DispatcherTimer.RunOnce(() => _ = HideAsync(), delay);
    }

    private static async Task HideAsync()
    {
        var window = _window;
        if (window is null) return;
        _window = null;

        try
        {
            if (AnimationService.IsEnabled)
                await AnimationService.FadeAsync(
                    window,
                    window.Opacity,
                    0d,
                    CrossFadeDuration.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            LogWrapper.Debug(ex, "UI", "启动画面淡出失败");
        }
        finally
        {
            try
            {
                window.Close();
            }
            catch (Exception ex)
            {
                LogWrapper.Debug(ex, "UI", "关闭启动画面失败");
            }

            LogWrapper.Debug("UI", $"启动画面已关闭（显示 {_visibleSince?.ElapsedMilliseconds ?? 0} ms）");
        }
    }
}
