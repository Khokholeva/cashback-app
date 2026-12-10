using CommunityToolkit.Maui.Views;
namespace cashback_maui.Views;
public partial class ColorPickerPopup : Popup<string>
{
    public ColorPickerPopup(string initialColor)
    {
        InitializeComponent();
        HexEntry.Text = initialColor;
    }

    private void OnColorTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string hexColor)
        {
            HexEntry.Text = hexColor;
        }
    }

    private async void OnOkClicked(object sender, EventArgs e)
    {
        await CloseAsync(HexEntry.Text);
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync(null);
    }
}