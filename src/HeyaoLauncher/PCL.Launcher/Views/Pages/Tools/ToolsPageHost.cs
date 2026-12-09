using Avalonia.Controls;
using PCL.Core.App.Localization;
using PCL.Navigation;

namespace PCL.Views.Pages.Tools;

/// <summary>工具页宿主：左栏常驻一份，右栏按子页描述缓存。</summary>
public sealed class ToolsPageHost : IPageHost
{
    private readonly PageDescriptor _descriptor;
    private readonly PageToolsLeft _left;
    private readonly PageViewFactory _pageViews;
    private readonly Dictionary<SubPageId, Control> _rightPages = new();

    public ToolsPageHost(
        PageDescriptor descriptor,
        PageToolsLeft left,
        INavigationService navigation,
        PageViewFactory pageViews)
    {
        _descriptor = descriptor;
        _pageViews = pageViews;
        _left = left;
        _left.PageSelected += sub =>
            navigation.GoTo(new PageLocation(PageIds.Tools, sub));
        _left.AttachPageProvider(GetOrCreatePage);
    }

    public PageId Page => PageIds.Tools;

    public MainTab? Tab => MainTab.Tools;

    public double LeftWidth => _descriptor.LeftWidth;

    public string GetTitle(PageRoute stack)
    {
        var sub = _descriptor.NormalizeSubPage(stack.SubPage);
        var descriptor = _descriptor.FindSubPage(sub);
        return descriptor is null ? string.Empty : Lang.Text(descriptor.TitleKey);
    }

    public Control? GetLeft(PageRoute stack)
    {
        var sub = _descriptor.NormalizeSubPage(stack.SubPage);
        _left.Select(sub);
        return _left;
    }

    public Control GetRight(PageRoute stack)
    {
        var sub = _descriptor.NormalizeSubPage(stack.SubPage);
        return GetOrCreatePage(sub)!;
    }

    private Control? GetOrCreatePage(SubPageId subPage)
    {
        subPage = _descriptor.NormalizeSubPage(subPage);
        if (_rightPages.TryGetValue(subPage, out var cached))
            return cached;

        var descriptor = _descriptor.FindSubPage(subPage);
        if (descriptor is null)
            return null;
        var page = _pageViews.Create(descriptor, new PageRoute(PageIds.Tools, subPage));
        _rightPages[subPage] = page;
        return page;
    }
}
