using cashback_infrastructure.Analytics;
using cashback_maui.Navigation;
using cashback_maui.Views.Loading;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class CashbacksView : ListingContentView
{
    private readonly BankCardListViewModel viewModel;
    private readonly IContentManager contentManager;
    private readonly Func<IContentManager, BankCardListItem?, RedactBankCardView> createAddView;
    private readonly Func<IContentManager, BankCardListItem, WatchBankCardView> createWatchView;

    private bool _isLoaded = false;

    public CashbacksView(
        TopPanelRoot topPanel,
        IContentManager contentManager,
        BankCardListViewModel viewModel,
        Func<IContentManager, BankCardListItem?, RedactBankCardView> createAddView,
        Func<IContentManager, BankCardListItem, WatchBankCardView> createWatchView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.createAddView = createAddView;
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

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        var addView = createAddView(contentManager, null);
        contentManager.NavigateTo(addView);
    }

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        viewModel.ApplyFilter(e.NewTextValue);
    }

    public void OnCardTapped(object sender, EventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is BankCardListItem tappedCard)
        {
            MetricCounters.ReportBankCardWatch();
            var watchView = createWatchView(contentManager, tappedCard);
            contentManager.NavigateTo(watchView);
        }
    }

    public async Task OpenByIdAsync(int id)
    {
        await EnsureLoadedAsync();

        if (!viewModel.AllCards.TryGetValue(id, out var value))
        {
            SemanticScreenReader.Announce("Что-то пошло не так и мы не смогли открыть банковскую карту. Похоже, она уже удалена");
            return;
        }
        contentManager.NavigateTo(createWatchView(contentManager, value));
    }
}