using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class BarcodeFullscreenPopup : Popup
{
    public BarcodeFullscreenPopup(WatchDiscountCardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}