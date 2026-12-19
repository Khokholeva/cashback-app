using cashback_infrastructure.Analytics;
using cashback_maui.Navigation;
using cashback_maui.Views.Loading;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class PromotionView : ListingContentView
{
    private readonly PromotionViewModel _viewModel;
    private readonly IContentManager _contentManager;
    private readonly Func<IContentManager, PromoCodeListItem?, RedactPromocodeView> _createRedactView;
    private readonly Func<IContentManager, PromoCodeListItem, WatchPromocodeView> _createWatchView;
    private bool _isLoaded;
    private bool _suppressNextCardTap;

    public PromotionView(
        TopPanelRoot topPanel,
        PromotionViewModel viewModel,
        IContentManager contentManager,
        Func<IContentManager, PromoCodeListItem?, RedactPromocodeView> createRedactView,
        Func<IContentManager, PromoCodeListItem, WatchPromocodeView> createWatchView) : base(topPanel)
    {
        InitializeComponent();
        TopPanelHost.Content = topPanel;

        _viewModel = viewModel;
        _contentManager = contentManager;
        _createRedactView = createRedactView;
        _createWatchView = createWatchView;
        BindingContext = _viewModel;
    }

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        var view = _createRedactView(_contentManager, null);
        _contentManager.NavigateTo(view);
    }

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        _viewModel.ApplyFilter(e.NewTextValue);
    }

    protected override async Task LoadInternalAsync()
    {
        if (_isLoaded) return;

        LoadingView.IsVisible = true;
        CardsListView.IsVisible = false;
        await Task.Delay(50);
        try
        {
            await _viewModel.LoadAsync();
            _isLoaded = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
        finally
        {
            LoadingView.IsVisible = false;
            CardsListView.IsVisible = true;
        }
    }

    private async void OnStatusCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox checkBox ||
            checkBox.BindingContext is not PromoCodeListItem item)
            return;

        // Защита от повторного вызова при обновлении BindingContext.
        if (item.PromotionEntity.IsUsed == e.Value)
            return;

        await _viewModel.ChangePromocodeIsUsed(item);
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
        button.BindingContext is not PromoCodeListItem item)
            return;

        _suppressNextCardTap = true;

        await Clipboard.Default.SetTextAsync(item.PromotionEntity.Code);

        var originalText = button.Text;
        var originalColor = button.TextColor;

        button.Text = "✓";
        button.TextColor = Color.FromArgb("#2E7D32");

        await Task.Delay(1200);

        button.Text = originalText;
        button.TextColor = originalColor;

        SemanticScreenReader.Announce("Промокод скопирован");

        await Task.Delay(50);
        _suppressNextCardTap = false;
    }

    private void OnCardTapped(object sender, TappedEventArgs e)
    {
        if (_suppressNextCardTap) return;

        PromoCodeListItem? item = null;

        if (sender is Border recognizer &&
            recognizer.BindingContext is PromoCodeListItem fromRecognizer)
        {
            item = fromRecognizer;
        }
        else if (sender is VisualElement element &&
                 element.BindingContext is PromoCodeListItem fromElement)
        {
            item = fromElement;
        }

        if (item is null) return;
        MetricCounters.ReportPromocodeWatch();
        var view = _createWatchView(_contentManager, item);
        _contentManager.NavigateTo(view);
    }

    public async Task OpenByIdAsync(int id)
    {
        await EnsureLoadedAsync();

        if (!_viewModel.AllPromocodes.TryGetValue(id, out var value))
        {
            SemanticScreenReader.Announce("Что-то пошло не так и мы не смогли открыть промокод. Похоже, он уже удалён");
            return;
        }
        _contentManager.NavigateTo(_createWatchView(_contentManager, value));
    }
}