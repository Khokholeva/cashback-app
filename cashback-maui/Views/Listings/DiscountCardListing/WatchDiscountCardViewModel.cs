using cashback_domain.Entities.Cards.Discount_Card;
using cashback_infrastructure;
using cashback_infrastructure.Analytics;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using ZXing.Net.Maui;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class WatchDiscountCardViewModel : ObservableObject
{
    [ObservableProperty] private string cardName;
    [ObservableProperty] private string cardNumber;
    [ObservableProperty] private ImageSource? barcodeImage;
    [ObservableProperty] private bool hasBarcode;
    [ObservableProperty] private ImageSource? fullscreenBarcodeImage;
    [ObservableProperty] private bool isFullscreenBarcodeLoading;
    [ObservableProperty] private string shopName;

    [ObservableProperty] private int? notificationDay;
    [ObservableProperty] private TimeSpan? notificationTime;
    public bool HasNotification => NotificationDay.HasValue && NotificationTime.HasValue;

    private IBarcode? _barcode;

    public ObservableCollection<CategoryListItem> Categories { get; } = new();

    public bool HasCategories => Categories.Count > 0;

    public WatchDiscountCardViewModel(DiscountCardListItem fillData, DiscountCardListViewModel listViewModel)
    {
        var entity = fillData.CardEntity;
        CardName = entity.Name;
        CardNumber = entity.Barcode?.Value ?? string.Empty;  // Имя свойства штрихкода в вашей сущности
        HasBarcode = !string.IsNullOrWhiteSpace(CardNumber);

        // Если штрихкод есть — генерируем картинку в фоне
        if (HasBarcode && entity.Barcode is not null)
        {
            _ = LoadBarcodeImage(entity.Barcode);
            _barcode = entity.Barcode;
        }

        if (entity.NotificationDay is int day && entity.NotificationTime is TimeSpan time)
        {
            NotificationDay = day;
            NotificationTime = time;
        }

        // Загружаем категории (если они есть в сущности, иначе пустой список)
        // Предполагается, что у карты лояльности есть словарь категорий, как у банковской
        if (entity.CategoryIdToCashbackValue is not null)
        {
            foreach (var kv in entity.CategoryIdToCashbackValue)
            {
                Categories.Add(new CategoryListItem(
                    listViewModel.MCCsIdsToNames[kv.Key],
                    kv.Value.ToString()));
            }
        }

        shopName = listViewModel.GetCardShopInfo(entity).Name;

        //наверно для view тут?
        MetricCounters.ReportDiscountCardView();
    }

    private async Task LoadBarcodeImage(IBarcode barcode)
    {
        try
        {
            using var stream = new MemoryStream();

            // Генерируем в поток
            await BarcodeGenerators.GenerateFormatToStream(
                barcode.ToBarcodeResult(),
                stream,
                600,
                200);

            // 1. ИЗВЛЕКАЕМ БАЙТЫ (пока поток еще открыт)
            var bytes = stream.ToArray();

            // 2. ВОЗВРАЩАЕМ НОВЫЙ ПОТОК КАЖДЫЙ РАЗ, когда UI просит картинку (чтобы он не пытался отрисовать закрытый поток, не выдавая ничего)
            BarcodeImage = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка генерации штрихкода: {ex.Message}");
        }
    }

    public async Task EnsureFullscreenBarcodeAsync()
    {
        if (FullscreenBarcodeImage is not null || _barcode is null) return;

        IsFullscreenBarcodeLoading = true;
        try
        {
            var display = DeviceDisplay.Current.MainDisplayInfo;
            int width = (int)(display.Width / display.Density);
            int height = (int)(display.Height / display.Density);

            using var stream = new MemoryStream();
            await BarcodeGenerators.GenerateVerticalFullscreenAsync(
                _barcode.ToBarcodeResult(), stream, width, height);

            var bytes = stream.ToArray();
            FullscreenBarcodeImage = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка генерации полноэкранного штрихкода: {ex.Message}");
        }
        finally
        {
            IsFullscreenBarcodeLoading = false;
        }
    }
}