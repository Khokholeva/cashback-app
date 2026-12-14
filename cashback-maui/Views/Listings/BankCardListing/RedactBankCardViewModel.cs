using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_maui.EntitiesFromUI;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public partial class RedactBankCardViewModel : ObservableObject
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

        // При изменении этого свойства, Date и Time автоматически скроются/покажутся
        [ObservableProperty]
        private bool areNotificationsEnabled;

        [ObservableProperty]
        private int selectedDay = 1;

        [ObservableProperty]
        private TimeSpan selectedTime = new TimeSpan(12, 0, 0);

        // Список дней от 1 до 28
        public List<int> AvailableDays { get; } = Enumerable.Range(1, 28).ToList();

        [ObservableProperty]
        private string expiresMonth = string.Empty;

        [ObservableProperty]
        private string expiresYear = string.Empty;

        // Событие для закрытия страницы (возврата назад)
        public event Action<bool>? OnCloseRequested; //Аргумент - сохранили ли мы данные при вызове функции
        public event Action? OnEditCategoriesRequested;
        [ObservableProperty]
        private bool isDirty = false;
        public ObservableCollection<CategoryListItem> Categories { get; } = [];
        public Action<string> ShowFillAllFieldsAlert;
        public event Action<int>? ScrollToCategoryRequested;
        public event Action<string>? ScrollToFieldRequested;

        public RedactBankCardViewModel(BankCardListViewModel listViewModel, BankCardListItem? fillData)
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
                        Categories.Add(new CategoryListItem(
                            _listViewModel.MCCsIdsToNames[kv.Key],
                            kv.Value.ToString()));
                    }
                }


                AreNotificationsEnabled = fillData.CardEntity.NextNotification is not null;
                if (AreNotificationsEnabled)
                {
                    selectedDay = fillData.CardEntity.NextNotification.Value.Day;
                    selectedTime = fillData.CardEntity.NextNotification.Value.TimeOfDay;
                }
            }

            Categories.CollectionChanged += (s, e) => IsDirty = true;

            // В самом конце конструктора сбрасываем флаг, 
            // так как начальное заполнение не считается изменением пользователя
            IsDirty = false;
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

            DateTime? nextNotification = null;

            if (AreNotificationsEnabled)
            {
                var now = DateTime.Now;

                // Создаем дату на текущий месяц с выбранным днем и временем
                // (Мы используем год и месяц текущей даты)
                var targetDate = new DateTime(now.Year, now.Month, SelectedDay, SelectedTime.Hours, SelectedTime.Minutes, 0);

                // Если пользователь выбрал день, который уже прошел в этом месяце,
                // то переносим уведомление на следующий месяц
                if (targetDate <= now)
                {
                    targetDate = targetDate.AddMonths(1);
                }

                nextNotification = targetDate;
            }

            System.Diagnostics.Debug.WriteLine($"bankname {BankName}");
            await _listViewModel.SaveAsync(
                new BankCardFromUI(
                    Categories
                    .ToDictionary(
                        c => _listViewModel.MCCsNamesToIds[c.Name],
                        c => double.Parse(c.ValueString, CultureInfo.InvariantCulture)
                        ),
                    _listViewModel.BankNameToBank[BankName],
                    Note,
                    int.TryParse(Limit, out var res) ? res : null,
                    LastDigits,
                    string.Join("/", [ExpiresMonth, ExpiresYear]),
                    SelectedColorHex,
                    CardName,
                    nextNotification,
                    _originalItem is null ? null : _originalItem.CardEntity.Id
                    )
                );

            OnCloseRequested?.Invoke(true); // Закрываем экран после сохранения

            IsDirty = false;
        }

        [RelayCommand]
        private void Cancel()
        {
            OnCloseRequested?.Invoke(false);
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

        // Генерирует публичное свойство AddCategoryCommand
        [RelayCommand]
        private void AddCategory()
        {
            Categories.Add(new CategoryListItem("", string.Empty));
            IsDirty = true;
        }

        // CommunityToolkit.Mvvm автоматически вызывает эти методы при изменении свойств
        partial void OnLastDigitsChanged(string value) => IsDirty = true;
        partial void OnExpiresMonthChanged(string? oldValue, string newValue)
        {
            IsDirty = true;
            if (!Regex.IsMatch(newValue, @"^[0-9]+$") || !int.TryParse(newValue, out var res))
                expiresMonth = oldValue ?? string.Empty;
            else if (res < 0)
                expiresMonth = "0";
            else if (res > 12)
                expiresMonth = "12";
        }
        partial void OnExpiresYearChanged(string value) => IsDirty = true;
        partial void OnSelectedColorHexChanged(string value) => IsDirty = true;
        partial void OnNoteChanged(string value) => IsDirty = true;
        partial void OnLimitChanged(string value) => IsDirty = true;
        partial void OnAreNotificationsEnabledChanged(bool value) => IsDirty = true;

        private async Task<bool> CheckAndAddCategories()
        {

            // 2. Делаем локальную копию списка, чтобы безопасно читать его в цикле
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

                // 4. Если категории нет в базе
                if (!_listViewModel.MCCsNamesToIds.ContainsKey(category.Name))
                    await _listViewModel.SaveMCCAsync(new MCCFromUI(category.Name, null));
            }

            return true;
        }

        private bool ValidateAllFields()
        {
            var validationRes = (true, "");
            if (string.IsNullOrWhiteSpace(BankName))
                validationRes = (false, "имя банка");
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
}
