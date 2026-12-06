using cashback_domain.Entities;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class CashbacksView : ListingContentView
{
    private readonly RedactBankCardView addView;
    private readonly BankCardListViewModel viewModel;
    private readonly IContentManager contentManager;

    private bool _isLoaded = false; // Защита от повторной загрузки

    public CashbacksView(
        TopPanelRoot topPanel,
        IContentManager contentManager,
        // Это была заглушка для меня, так делать нельзя, addview через func создаётся, ему нужно будет contentManager передавать
        RedactBankCardView addView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.addView = addView;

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
        throw new Exception();
    }

    public override void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        throw new Exception();
    }
}