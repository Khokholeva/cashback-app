using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using ZXing.Net.Maui;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using cashback_infrastructure;
using cashback_domain.Entities.Cards.Discount_Card;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class WatchDiscountCardViewModel : ObservableObject
{
    [ObservableProperty] private string cardName;
    [ObservableProperty] private string cardNumber;
    [ObservableProperty] private ImageSource? barcodeImage;
    [ObservableProperty] private bool hasBarcode;

    public ObservableCollection<CategoryListItem> Categories { get; } = new();

    public WatchDiscountCardViewModel(DiscountCardListItem fillData, DiscountCardListViewModel listViewModel)
    {
        var entity = fillData.CardEntity;
        CardName = entity.Name;
        CardNumber = entity.Barcode.Value; // Имя свойства штрихкода в вашей сущности
        HasBarcode = !string.IsNullOrWhiteSpace(CardNumber);

        // Если штрихкод есть — генерируем картинку в фоне
        if (HasBarcode)
            LoadBarcodeImage(entity.Barcode);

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
    }

    private void LoadBarcodeImage(IBarcode barcode)
    {
        try
        {
            using var stream = new MemoryStream();

            // Генерируем в поток
            BarcodeGenerators.GenerateFormatToStream(
                barcode.ToBarcodeResult(),
                stream,
                600,
                200);

            // Превращаем байты в ImageSource для MAUI
            BarcodeImage = ImageSource.FromStream(() => stream);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка генерации штрихкода: {ex.Message}");
        }
    }
}