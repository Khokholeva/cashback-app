using cashback_domain.Entities;
using cashback_infrastructure.Analytics;
using cashback_maui.Application_layer.Notifications; //// 0
using cashback_maui.EntitiesFromUI;
using cashback_maui.Extensions;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Text.RegularExpressions;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public partial class RedactBankCardViewModel : BaseRedactCardViewmodel
    {
        private readonly BankCardListViewModel _listViewModel;
        private readonly BankCardListItem? _originalItem; // null, если создаем новую

        private const string StartBankName = RedactBankCardView.BankDefault;

        [ObservableProperty]
        private string bankName = StartBankName;

        [ObservableProperty]
        private string cardName = string.Empty;

        [ObservableProperty]
        private string lastDigits = string.Empty;

        [ObservableProperty]
        private string selectedColorHex = "#FF0000"; // Цвет по умолчанию

        [ObservableProperty]
        private string note = string.Empty;

        [ObservableProperty]
        private string limit = string.Empty;



        // Список дней от 1 до 31
        public List<int> AvailableDays { get; } = Enumerable.Range(1, 31).ToList();

        protected override IReadOnlyDictionary<string, int> MCCsNamesToIDs => _listViewModel.MCCsNamesToIds;

        [ObservableProperty]
        private string expiresMonth = string.Empty;

        [ObservableProperty]
        private string expiresYear = string.Empty;

        // Событие для закрытия страницы (возврата назад)
        public event Action<BankCardListItem?>? OnCloseRequested;

        public RedactBankCardViewModel(BankCardListViewModel listViewModel,
            BankCardListItem? fillData,
            INotificationManager notificationManager
            ) : base(notificationManager)
        {
            _listViewModel = listViewModel;
            _originalItem = fillData;
            

            if (fillData is not null)
            {
                // Заполняем поля, если редактируем существующую карту
                BankName = fillData.CardEntity.Bank.Name;
                CardName = fillData.CardEntity.Name;
                LastDigits = fillData.CardEntity.LastDigits ?? "";
                SelectedColorHex = fillData.CardEntity.BackGroundColor;
                Note = fillData.CardEntity.AdditionalInfo ?? "";
                Limit = fillData.CardEntity.Limit?.ToString() ?? "";

                var parts = fillData.CardEntity.Expires?.Split('/');
                if (parts is not null)
                {
                    if (parts.Length == 2)
                    {
                        ExpiresMonth = parts[0].Trim();
                        ExpiresYear = parts[1].Trim();
                    }
                    else
                    {
                        ExpiresMonth = fillData.CardEntity.Expires;
                    }
                }


                if (fillData.CardEntity.MccIdToCashbackValue is not null)
                {
                    // Правильное заполнение существующей коллекции, чтобы не ломать биндинги
                    foreach (var kv in fillData.CardEntity.MccIdToCashbackValue)
                    {
                        if (_listViewModel.MCCsIdsToNames.TryGetValue(kv.Key, out var mccName))
                        {
                            Categories.Add(new CategoryListItem(mccName, kv.Value.ToString()));
                        }
                    }
                }


                AreNotificationsEnabled = fillData.CardEntity.NotificationTime is not null;


                if (AreNotificationsEnabled)
                {
                    SelectedDay = fillData.CardEntity.NotificationDay!.Value;
                    SelectedTime = fillData.CardEntity.NotificationTime!.Value;
                }
            }

            Categories.CollectionChanged += (s, e) => IsDirty = true;

            // В самом конце конструктора сбрасываем флаг, 
            // так как начальное заполнение не считается изменением пользователя
            IsDirty = false;
            changedCategories = false;
            _isInitializing = false;
        }

        //[RelayCommand]
        //private void EditCategories()
        //{
        //    OnEditCategoriesRequested?.Invoke();
        //}

        [RelayCommand]
        private async Task Save()
        {
            if (!await CheckAndAddCategories())
                return;
            if (!ValidateAllFields())
                return;

            var previousNotification = _originalItem?.CardEntity.NotificationTime;
            var previousNotificationDay = _originalItem?.CardEntity.NotificationDay;

            var mccDict = new Dictionary<int, double>();

            foreach (var c in Categories)
                mccDict[_listViewModel.MCCsNamesToIds[c.Name]] = double.Parse(c.ValueString.Replace(",", "."), CultureInfo.InvariantCulture);

            var savedCard = await _listViewModel.SaveAsync( //// 0
                new BankCardFromUI(
                    mccDict,
                    _listViewModel.BankNameToBank[BankName],
                    Note,
                    int.TryParse(Limit, out var res) ? res : null,
                    LastDigits,
                    string.IsNullOrWhiteSpace(ExpiresMonth) || string.IsNullOrWhiteSpace(ExpiresYear) ? null : string.Join("/", [ExpiresMonth, ExpiresYear]),
                    SelectedColorHex,
                    CardName,
                    AreNotificationsEnabled ? SelectedTime : null,
                    _originalItem?.CardEntity.Id,
                    AreNotificationsEnabled ? SelectedDay : null
                )
            );

            ScheduleNotification(previousNotification, previousNotificationDay, savedCard.CardEntity);

            OnCloseRequested?.Invoke(savedCard); // Закрываем экран после сохранения

            if (_originalItem is not null && !_originalItem.CardEntity.MccIdToCashbackValue.IsDictEqualTo(mccDict))
                MetricCounters.ReportBankCardEditCategories();

            IsDirty = false;
            changedCategories = false;

        }

        [RelayCommand]
        private void Cancel()
        {
            OnCloseRequested?.Invoke(null);
        }



        [RelayCommand]
        private void DeleteCategory(CategoryListItem item)
        {
            if (item != null)
            {
                Categories.Remove(item);
                IsDirty = true;
                changedCategories = true;
            }
        }

        // Генерирует публичное свойство AddCategoryCommand
        [RelayCommand]
        private void AddCategory()
        {
            Categories.Add(new CategoryListItem("", string.Empty));
            InvokeScrollToCategoryRequested(Categories.Count - 1);
            IsDirty = true;
            changedCategories = true;
        }

        // CommunityToolkit.Mvvm автоматически вызывает эти методы при изменении свойств
        partial void OnLastDigitsChanged(string? oldValue, string newValue)
        {
            IsDirty = true;

            if (string.IsNullOrWhiteSpace(newValue))
                return;

            if (!Regex.IsMatch(newValue, @"^[0-9]+$"))
                expiresMonth = oldValue ?? string.Empty;
        }
        partial void OnExpiresMonthChanged(string? oldValue, string newValue)
        {
            IsDirty = true;

            if (string.IsNullOrWhiteSpace(newValue))
                return;

            if (!Regex.IsMatch(newValue, @"^[0-9]+$"))
                expiresMonth = oldValue ?? string.Empty;
            else if (int.TryParse(newValue, out var res))
            {
                if (res < 0)
                    expiresMonth = "01";
                else if (res > 12)
                    expiresMonth = "12";
            }
        }
        partial void OnExpiresYearChanged(string value) => IsDirty = true;
        partial void OnSelectedColorHexChanged(string value) => IsDirty = true;
        partial void OnNoteChanged(string value) => IsDirty = true;
        partial void OnLimitChanged(string? oldValue, string newValue)
        {
            IsDirty = true;

            if (string.IsNullOrWhiteSpace(newValue))
                return;

            if (!Regex.IsMatch(newValue, @"^[0-9]+$"))
                expiresMonth = oldValue ?? string.Empty;
        }

        private bool ValidateAllFields()
        {
            var validationRes = (true, "");
            if (string.IsNullOrWhiteSpace(BankName))
                validationRes = (false, "имя банка");
            if (string.IsNullOrWhiteSpace(CardName))
                validationRes = (false, "имя карты");
            if (string.IsNullOrWhiteSpace(ExpiresMonth) && !string.IsNullOrWhiteSpace(ExpiresYear))
                validationRes = (false, "год истечения срока годности");
            if (!string.IsNullOrWhiteSpace(ExpiresMonth) && string.IsNullOrWhiteSpace(ExpiresYear))
                validationRes = (false, "месяц истечения срока годности");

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
}
