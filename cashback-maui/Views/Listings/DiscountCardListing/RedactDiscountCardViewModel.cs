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

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class RedactDiscountCardViewModel : ObservableObject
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
    [ObservableProperty] private bool areNotificationsEnabled;
    [ObservableProperty] private int selectedDay = 1;
    [ObservableProperty] private TimeSpan selectedTime = new TimeSpan(12, 0, 0);

    [ObservableProperty] private bool isDirty = false;

    public List<int> AvailableDays { get; } = Enumerable.Range(1, 31).ToList();
    public List<string> BarcodeTypes { get; } = BarcodeExtensions.StringToBarcodeType.Keys.ToList();
    public ObservableCollection<CategoryListItem> Categories { get; } = [];

    // События и делегаты (аналогично BankCard)
    public event Action<DiscountCardListItem?>? OnCloseRequested;
    public Action<string>? ShowFillAllFieldsAlert;
    public event Action<int>? ScrollToCategoryRequested;
    public event Action<string>? ScrollToFieldRequested;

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

            AreNotificationsEnabled = entity.NextNotification is not null;
            if (AreNotificationsEnabled && entity.NextNotification.HasValue)
            {
                SelectedDay = entity.NotificationDay ?? 1; //// 0
                SelectedTime = entity.NextNotification.Value.TimeOfDay;
            }

            if (entity.CategoryIdToCashbackValue is not null)
            {
                foreach (var kv in entity.CategoryIdToCashbackValue)
                {
                    Categories.Add(new CategoryListItem(
                        _listViewModel.MCCsIdsToNames[kv.Key],
                        kv.Value.ToString()));
                }
            }
        }

        // Подписываемся на изменение коллекции
        Categories.CollectionChanged += (s, e) => IsDirty = true;

        // Сбрасываем флаг после инициализации
        IsDirty = false;
    }

    // --- Отслеживание изменений свойств ---
    partial void OnShopNameChanged(string value) => IsDirty = true;
    partial void OnCardNameChanged(string value) => IsDirty = true;
    partial void OnCardNumberChanged(string value) => IsDirty = true;
    partial void OnBarcodeTypeChanged(string value) => IsDirty = true;
    partial void OnSelectedColorHexChanged(string value) => IsDirty = true;
    partial void OnAreNotificationsEnabledChanged(bool value) => IsDirty = true;
    partial void OnSelectedDayChanged(int value) => IsDirty = true;
    partial void OnSelectedTimeChanged(TimeSpan value) => IsDirty = true;


    [RelayCommand]
    private void AddCategory()
    {
        Categories.Add(new CategoryListItem("", string.Empty));
        ScrollToCategoryRequested?.Invoke(Categories.Count - 1);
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

        DateTime? nextNotification = null; //// 0

        if (AreNotificationsEnabled)
        {
            var now = DateTime.Now;

            var year = now.Year;
            var month = now.Month;

            var daysInMonth = DateTime.DaysInMonth(year, month);
            var day = Math.Min(SelectedDay, daysInMonth);

            var targetDate = new DateTime(
                year,
                month,
                day,
                SelectedTime.Hours,
                SelectedTime.Minutes,
                0
            );

            if (targetDate <= now)
            {
                var nextMonth = now.AddMonths(1);

                year = nextMonth.Year;
                month = nextMonth.Month;

                daysInMonth = DateTime.DaysInMonth(year, month);
                day = Math.Min(SelectedDay, daysInMonth);

                targetDate = new DateTime(
                    year,
                    month,
                    day,
                    SelectedTime.Hours,
                    SelectedTime.Minutes,
                    0
                );
            }

            nextNotification = targetDate;
        }

        // Получаем ID магазина по его имени (предполагается, что у вас есть такой маппинг)
        // Если у вас магазины хранятся иначе, замените эту строку на получение ID
        int shopId = _listViewModel.NameToShop[ShopName].Id!.Value;

        // Создаем штрихкод, если введены данные
        IBarcode? barcode = string.IsNullOrWhiteSpace(CardNumber)
            ? null
            : new BarcodeFromUI(BarcodeType, CardNumber);

        var res = await _listViewModel.SaveAsync( //// 0
            new DiscountCardFromUI(
                barcode,
                shopId,
                SelectedColorHex,
                CardName,
                Categories.ToDictionary(
                    c => _listViewModel.MCCsNamesToIds[c.Name],
                    c => double.Parse(c.ValueString, CultureInfo.InvariantCulture)
                ),
                nextNotification,
                _originalItem?.CardEntity.Id,
                AreNotificationsEnabled ? SelectedDay : null
            )
        );

        await _notificationManager.ScheduleDiscountCardNotification(res.CardEntity);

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

    private async Task<bool> CheckAndAddCategories()
    {
        var categoriesCopy = Categories.ToList();

        for (var i = 0; i < categoriesCopy.Count; i++)
        {
            var category = categoriesCopy[i];
            if (category.IsErrorName ^ category.IsErrorValue)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    ShowFillAllFieldsAlert?.Invoke(category.IsErrorName ? "имя категории" : "процент кэшбека");
                    ScrollToCategoryRequested?.Invoke(i);
                });
                return false;
            }

            if (category.IsErrorName && category.IsErrorValue)
                continue;

            if (!_listViewModel.MCCsNamesToIds.ContainsKey(category.Name))
                await _listViewModel.SaveMCCAsync(new MCCFromUI(category.Name, null));
        }

        return true;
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
                ShowFillAllFieldsAlert?.Invoke(validationRes.Item2);
                ScrollToFieldRequested?.Invoke(validationRes.Item2);
            });
            return false;
        }

        return true;
    }
}
