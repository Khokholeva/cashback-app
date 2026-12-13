using ZXing.Net.Maui;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class BarcodeScannerView : ContentView
{
    public event Action<string, string>? BarcodeScanned;

    private bool _isScanned = false;

    public BarcodeScannerView()
    {
        InitializeComponent();
    }

    private void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (_isScanned) return;

        var result = e.Results.FirstOrDefault();
        if (result != null)
        {
            _isScanned = true; // Блокируем повторные вызовы

            // Отключаем сканер, чтобы не спамило
            CameraBarcodeReader.IsDetecting = false;

            // Отправляем результат
            BarcodeScanned?.Invoke(result.Value, result.Format.ToString().ToLower());

            // Даем камере 300 мс, чтобы корректно отключиться, и только потом шлем событие
            Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(300), () =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    BarcodeScanned?.Invoke(result.Value, result.Format.ToString());
                });
            });
        }
    }
}