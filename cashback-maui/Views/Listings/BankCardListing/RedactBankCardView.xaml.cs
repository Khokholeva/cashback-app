using cashback_maui.Navigation;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class RedactBankCardView : ContentView
{
    private readonly BankCardListViewModel viewModel;

    public RedactBankCardView(
    IContentManager contentManager,
    BankCardListViewModel viewModel,
    BankCardListItem fillData)
    {
        InitializeComponent();
    }
}