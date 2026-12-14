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
        var width = display.Width / display.Density;
        var height = display.Height / display.Density;
        DesiredSize = new Size(width, height);
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}