using Avalonia.Controls;
using PCL.Core.App.Localization;
using PCL.Core.UI.Dialogs;
using PCL.Navigation;
using PCL.UI.Controls;
using PCL.UI.Controls.Navigation;
using PCL.Views.Pages.Setup;
using PCL.Views.Shell;

namespace PCL.Views.Pages.Tools;

/// <summary>“工具”页左栏：现承载游戏/启动器设置，因此同时支持刷新与初始化。</summary>
public partial class PageToolsLeft : MyPageLeft
{
    private static readonly PageDescriptor Page = PageCatalog.RequirePage(PageIds.Tools);
    private readonly List<(SubPageId Sub, MyListItem Item)> _items = [];
    private Func<SubPageId, Control?>? _pageProvider;
    private bool _isSynchronizing;

    public PageToolsLeft()
    {
        InitializeComponent();
        AnimatedControl = PanItem;
        BuildItems();
        AttachedToVisualTree += (_, _) => HiddenFeatureState.Changed += OnHiddenStateChanged;
        DetachedFromVisualTree += (_, _) => HiddenFeatureState.Changed -= OnHiddenStateChanged;
    }

    public PageToolsLeftViewModel ViewModel { get; } = new();

    public event Action<SubPageId>? PageSelected;

    public void AttachPageProvider(Func<SubPageId, Control?> provider)
    {
        _pageProvider = provider;
        BuildItems();
        ApplyHiddenState();
    }

    public override void OnNavigatedTo(PageParameter? parameter)
    {
        ApplyHiddenState();
    }

    public override void OnNavigatedFrom()
    {
    }

    public void Select(SubPageId subPage)
    {
        ViewModel.Select(Page.NormalizeSubPage(subPage));
        _isSynchronizing = true;
        try
        {
            PageNavigationListBuilder.Select(_items, ViewModel.SelectedPage);
        }
        finally
        {
            _isSynchronizing = false;
        }

        ApplyHiddenState();
    }

    public void ApplyHiddenState()
    {
        var visible = Page
            .VisibleSubPages(HiddenFeatureState.ForceShow)
            .Select(item => item.Id)
            .ToHashSet();
        foreach (var (sub, item) in _items)
            item.IsVisible = visible.Contains(sub);
    }

    public static SubPageId FirstVisible()
    {
        return Page.FirstVisibleSubPage();
    }

    public static bool IsSubPageHidden(SubPageId subPage)
    {
        return Page.VisibleSubPages().All(item => item.Id != subPage);
    }

    private void OnHiddenStateChanged()
    {
        BuildItems();
        Select(ViewModel.SelectedPage);
        ApplyHiddenState();
    }

    private void BuildItems()
    {
        var result = PageNavigationListBuilder.Build(
            Page,
            PanItem,
            HiddenFeatureState.ForceShow,
            sub =>
            {
                if (_isSynchronizing) return;
                ViewModel.Select(sub);
                PageSelected?.Invoke(sub);
            },
            _pageProvider,
            RefreshPage,
            sub => _ = ResetPageAsync(sub));
        _items.Clear();
        _items.AddRange(result.Items);
    }

    private void RefreshPage(SubPageId subPage)
    {
        try
        {
            var page = _pageProvider?.Invoke(subPage);
            if (page is IRefreshable refreshable)
                refreshable.Refresh();
            PageSelected?.Invoke(subPage);
        }
        catch (Exception ex)
        {
            LauncherCommon.Log(
                ex,
                "刷新工具子页面失败",
                LauncherLogLevel.Feedback,
                userSummary: Lang.Text("Setup.Error.OperationFailed"));
        }
    }

    private async Task ResetPageAsync(SubPageId subPage)
    {
        var messageKey = Page.FindSubPage(subPage)?.ResetMessageKey;
        if (messageKey is null) return;

        var result = await DialogService.Instance.ShowAsync(
            new TextDialogRequest
            {
                Title = Lang.Text("Setup.Left.Reset.Title"),
                Content = Lang.Text(messageKey),
                Buttons = DialogButtons.OkCancel,
                IsWarn = true
            });
        if (!result.IsConfirmed) return;

        var page = _pageProvider?.Invoke(subPage);
        if (page is ISetupResetPage resettable)
            resettable.Reset();
        PageSelected?.Invoke(subPage);
    }
}
