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
    private readonly Func<IContentManager, RedactBankCardView> createAddView;

    private bool _isLoaded = false;

    public CashbacksView(
        TopPanelRoot topPanel,
        IContentManager contentManager,
        BankCardListViewModel viewModel,
        Func<IContentManager, RedactBankCardView> createAddView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.createAddView = createAddView;

        BindingContext = viewModel;
    }

    public async void OnAppear()
    {
        if (_isLoaded) return;

        LoadingView.IsVisible = true;
        //CardsListView.IsVisible = false;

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
            //CardsListView.IsVisible = true;
        }
    }

    public override void OnPlusButtonClicked(
        object sender,
        EventArgs e)
    {
        var addView = createAddView(contentManager);
        contentManager.NavigateTo(addView);
    }

    public override void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        throw new Exception();
    }
}