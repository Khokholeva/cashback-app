using cashback_maui.Navigation;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class RedactBankCardView : ContentView
{
    public RedactBankCardView(
    IContentManager contentManager,
    BankCardListViewModel viewModel,
    BankCardListItem fillData)
    {
        InitializeComponent();
    }
}