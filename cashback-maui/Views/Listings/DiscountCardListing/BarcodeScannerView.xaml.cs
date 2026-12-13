using ZXing.Net.Maui;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class BarcodeScannerView : ContentView
{
    public event Action<string, string>? BarcodeScanned;

    public BarcodeScannerView()
    {
        InitializeComponent();
    }

    private void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        var result = e.Results.FirstOrDefault();
        if (result != null)
        {
            // Отключаем сканер, чтобы не спамило
            CameraBarcodeReader.IsDetecting = false;

            // Отправляем результат
            BarcodeScanned?.Invoke(result.Value, result.Format.ToString());
        }
    }
}