using CommunityToolkit.Maui.Views;
using cashback_maui.Views.Controls;

namespace cashback_maui.Views;
public partial class ColorPickerPopup : Popup<string>
{
    private bool _updatingColor;

    public ColorPickerPopup(string initialColor)
    {
        InitializeComponent();

        HexEntry.Text = initialColor;

        Palette.SetColor(initialColor);
        Palette.ColorChanged += OnPaletteColorChanged;
    }

    private void OnColorTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string hexColor)
        {
            HexEntry.Text = hexColor;
            Palette.SetColor(hexColor);
        }
    }

    // Изменение цвета непосредственно в палитре
    private void OnPaletteColorChanged(object? sender, Color color)
    {
        _updatingColor = true;

        int r = (int)Math.Round(color.Red * 255);
        int g = (int)Math.Round(color.Green * 255);
        int b = (int)Math.Round(color.Blue * 255);

        HexEntry.Text = $"#{r:X2}{g:X2}{b:X2}";

        _updatingColor = false;
    }

    // Ручное изменение HEX-кода
    private void OnHexTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_updatingColor || string.IsNullOrWhiteSpace(e.NewTextValue))
            return;

        try
        {
            Color color = Color.FromArgb(e.NewTextValue);

            Palette.SetColor(e.NewTextValue);
        }
        catch
        {
            // Пока пользователь вводит HEX, строка может быть неполной.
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