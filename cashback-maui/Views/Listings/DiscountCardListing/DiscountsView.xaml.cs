using cashback_infrastructure.Analytics;
using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class DiscountsView : ListingContentView
{
    private readonly DiscountCardListViewModel viewModel;
    private readonly IContentManager contentManager;
    private readonly Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView;
    private readonly Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> CreateAddView;

    private bool _isLoaded = false;

    public DiscountsView(
        TopPanelRoot topPanel,
        DiscountCardListViewModel viewModel,
        IContentManager contentManager,
        Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView,
        Func<IContentManager, DiscountCardListItem?, RedactDiscountCardView> CreateAddView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.CreateAddView = CreateAddView;
        this.createWatchView = createWatchView;

        BindingContext = viewModel;
    }

    protected override async Task LoadInternalAsync()
    {
        if (_isLoaded) return;

        LoadingView.IsVisible = true;
        CardsListView.IsVisible = false;
        await Task.Delay(50);
        try
        {
            await viewModel.LoadAsync();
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

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        viewModel.ApplyFilter(e.NewTextValue);
    }

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        var addView = CreateAddView(contentManager, null);
        contentManager.NavigateTo(addView);
    }

    public void OnCardTapped(object sender, EventArgs e)
    {
        if (sender is Border recognizer &&
            recognizer.BindingContext is DiscountCardListItem tappedCard)
        {
            MetricCounters.ReportDiscountCardWatch();
            var watchView = createWatchView(contentManager, tappedCard);
            contentManager.NavigateTo(watchView);
        }
    }

    public async Task OpenByIdAsync(int id)
    {
        await EnsureLoadedAsync();

        if (!viewModel.AllCards.TryGetValue(id, out var value))
        {
            SemanticScreenReader.Announce("Что-то пошло не так и мы не смогли открыть дисконтную карту. Похоже, она уже удалена");
            return;
        }
        contentManager.NavigateTo(createWatchView(contentManager, value));
    }
}