using cashback_domain.Entities;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.TopPanel;
using cashback_maui.Views.Loading;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class CashbacksView : ListingContentView
{
    private readonly BankCardListViewModel viewModel;
    private readonly IContentManager contentManager;
    private readonly Func<IContentManager, BankCardListItem?, RedactBankCardView> createAddView;

    private bool _isLoaded = false;

    public CashbacksView(
        TopPanelRoot topPanel,
        IContentManager contentManager,
        BankCardListViewModel viewModel,
        Func<IContentManager, BankCardListItem?, RedactBankCardView> createAddView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.createAddView = createAddView;

        BindingContext = viewModel;
    }

    public override async void OnAppear()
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

    public override void OnPlusButtonClicked(
        object sender,
        EventArgs e)
    {
        var addView = createAddView(contentManager, null);
        contentManager.NavigateTo(addView);
    }

    public override void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        viewModel.ApplyFilter(e.NewTextValue);
    }

    public void OnCardTapped(object sender, EventArgs e)
    {
        if (sender is TapGestureRecognizer recognizer &&
            recognizer.BindingContext is BankCardListItem tappedCard)
        {
            var watchView = createAddView(contentManager, tappedCard);
            contentManager.NavigateTo(watchView);
        }
    }
}