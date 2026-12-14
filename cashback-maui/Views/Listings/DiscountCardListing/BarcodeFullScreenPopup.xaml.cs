using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class BarcodeFullscreenPopup : Popup
{
    public BarcodeFullscreenPopup(WatchDiscountCardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        // Размер попапа = размер экрана в DIP (device-independent pixels)
        var display = DeviceDisplay.MainDisplayInfo;
        WidthRequest = display.Width / display.Density;
        HeightRequest = display.Height / display.Density;

        _ = viewModel.EnsureFullscreenBarcodeAsync();
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}