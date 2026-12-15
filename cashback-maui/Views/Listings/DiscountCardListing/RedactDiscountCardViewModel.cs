using System.Collections.ObjectModel;
using System.Globalization;
using cashback_domain.Entities;
using cashback_domain.Entities.Cards.Discount_Card;
using cashback_infrastructure;
using cashback_maui.EntitiesFromUI;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.Extensions;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class RedactDiscountCardViewModel : BaseRedactCardViewmodel
{
    private readonly INotificationManager _notificationManager; //// 0
    private readonly DiscountCardListViewModel _listViewModel;
    private readonly DiscountCardListItem? _originalItem;

    private const string StartShopName = RedactDiscountCardView.StartShopName;

    [ObservableProperty] private string shopName = StartShopName;
    [ObservableProperty] private string cardName = string.Empty;
    [ObservableProperty] private string cardNumber = string.Empty;
    [ObservableProperty] private string barcodeType = "EAN-13";
    [ObservableProperty] private string selectedColorHex = "#FF0000";
    [ObservableProperty] private int selectedDay = 1;
    [ObservableProperty] private TimeSpan selectedTime = new TimeSpan(12, 0, 0);



    public List<int> AvailableDays { get; } = Enumerable.Range(1, 31).ToList();
    public List<string> BarcodeTypes { get; } = BarcodeExtensions.StringToBarcodeType.Keys.ToList();

    protected override IReadOnlyDictionary<string, int> MCCsNamesToIDs => _listViewModel.MCCsNamesToIds;

    // События и делегаты (аналогично BankCard)
    public event Action<DiscountCardListItem?>? OnCloseRequested;

    public RedactDiscountCardViewModel(DiscountCardListItem? fillData, DiscountCardListViewModel listViewModel, INotificationManager notificationManager)
    {
        _originalItem = fillData;
        _listViewModel = listViewModel;
        _notificationManager = notificationManager;

        if (fillData is not null)
        {
            var entity = fillData.CardEntity;

            ShopName = _listViewModel.GetCardShopInfo(entity).Name;
            CardName = entity.Name;
            SelectedColorHex = entity.BackGroundColor;

            if (entity.Barcode is not null)
            {
                CardNumber = entity.Barcode.Value;
                BarcodeType = entity.Barcode.Format;
            }

            AreNotificationsEnabled = entity.NotificationTime is not null;
            if (AreNotificationsEnabled && entity.NotificationTime.HasValue)
            {
                SelectedDay = entity.NotificationDay ?? 1; //// 0
                SelectedTime = entity.NotificationTime.Value;
            }

            if (entity.CategoryIdToCashbackValue is not null)
            {
                foreach (var kv in entity.CategoryIdToCashbackValue)
                {
                    if (_listViewModel.MCCsIdsToNames.TryGetValue(kv.Key, out var mccName))
                    {
                        Categories.Add(new CategoryListItem(mccName, kv.Value.ToString()));
                    }
                }
            }
            
        }

        // Подписываемся на изменение коллекции
        Categories.CollectionChanged += (s, e) => IsDirty = true;

        // Сбрасываем флаг после инициализации
        IsDirty = false;
        _isInitializing = false;
    }

    // --- Отслеживание изменений свойств ---
    partial void OnShopNameChanged(string value) => IsDirty = true;
    partial void OnCardNameChanged(string value) => IsDirty = true;
    partial void OnCardNumberChanged(string value) => IsDirty = true;
    partial void OnBarcodeTypeChanged(string value) => IsDirty = true;
    partial void OnSelectedColorHexChanged(string value) => IsDirty = true;
    partial void OnSelectedDayChanged(int value) => IsDirty = true;
    partial void OnSelectedTimeChanged(TimeSpan value) => IsDirty = true;




    [RelayCommand]
    private void AddCategory()
    {
        Categories.Add(new CategoryListItem("", string.Empty));
        InvokeScrollToCategoryRequested(Categories.Count - 1);
        IsDirty = true;
    }

    [RelayCommand]
    private void DeleteCategory(CategoryListItem item)
    {
        if (item != null)
        {
            Categories.Remove(item);
            IsDirty = true;
        }
    }

    // --- СОХРАНЕНИЕ И ВАЛИДАЦИЯ ---

    [RelayCommand]
    private async Task Save()
    {
        if (!await CheckAndAddCategories())
            return;
        if (!ValidateAllFields())
            return;

        // Получаем ID магазина по его имени (предполагается, что у вас есть такой маппинг)
        // Если у вас магазины хранятся иначе, замените эту строку на получение ID
        int shopId = _listViewModel.NameToShop[ShopName].Id!.Value;

        // Создаем штрихкод, если введены данные
        IBarcode? barcode = string.IsNullOrWhiteSpace(CardNumber)
            ? null
            : new BarcodeFromUI(BarcodeType, CardNumber);

        var previousNotification = _originalItem?.CardEntity.NotificationTime;
        var previousNotificationDay = _originalItem?.CardEntity.NotificationDay;

        var mccDict = new Dictionary<int, double>();

        foreach (var c in Categories)
            mccDict[_listViewModel.MCCsNamesToIds[c.Name]] = double.Parse(c.ValueString.Replace(",", "."), CultureInfo.InvariantCulture);

        var res = await _listViewModel.SaveAsync( //// 0
            new DiscountCardFromUI(
                barcode,
                shopId,
                SelectedColorHex,
                CardName,
                mccDict,
                AreNotificationsEnabled ? SelectedTime : null,
                _originalItem?.CardEntity.Id,
                AreNotificationsEnabled ? SelectedDay : null
            )
        );

        if (previousNotification != (AreNotificationsEnabled ? SelectedTime : null) ||
                previousNotificationDay != (AreNotificationsEnabled ? SelectedDay : null)) //// 0
        {
            if (previousNotification is not null)
                await _notificationManager.CancelDiscountCardNotifications(res.CardEntity);

            if (AreNotificationsEnabled)
                await _notificationManager.ScheduleDiscountCardNotification(res.CardEntity);
        }

        IsDirty = false;
        OnCloseRequested?.Invoke(res); // Закрываем экран после сохранения
    }

    [RelayCommand]
    private void Cancel()
    {
        OnCloseRequested?.Invoke(null);
    }

    // Обработка результата сканирования
    public void ApplyScannedBarcode(string code, string format)
    {
        CardNumber = code;
        BarcodeType = format;
        IsDirty = true;
    }

    private bool ValidateAllFields()
    {
        var validationRes = (true, "");
        if (string.IsNullOrWhiteSpace(ShopName))
            validationRes = (false, "имя магазина");
        if (string.IsNullOrWhiteSpace(CardName))
            validationRes = (false, "имя карты");

        if (!validationRes.Item1)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                InvokeShowFillAllFieldsAlert(validationRes.Item2);
                InvokeScrollToFieldRequested(validationRes.Item2);
            });
            return false;
        }

        return true;
    }

    protected override async Task SaveMCCAsync(IMCCEntity entity)
    {
        await _listViewModel.SaveMCCAsync(entity);
    }
}
