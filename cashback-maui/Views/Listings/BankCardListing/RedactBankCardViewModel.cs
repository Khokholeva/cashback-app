using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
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

        private const string StartBankName = "Выберите банк";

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

            if (fillData != null)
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

                var MccIdsToNames = listViewModel.MCCsIdsToNames;
                if (fillData is not null)
                    Categories = new ObservableCollection<CategoryListItem>(
                        fillData.CardEntity.MccIdToCashbackValue
                        .Select(kv =>
                        new CategoryListItem(MccIdsToNames[kv.Key], kv.Value.ToString())));
                else
                    Categories = [];

                // AreNotificationsEnabled = ... (если есть)
            }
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
            if (!await ValidateAllFields())
                return;

            await _listViewModel.SaveAsync(
                new BankCardFromUI(
                    Categories
                    .ToDictionary(
                        c => _listViewModel.MCCsNamesToIds[c.Name],
                        c => double.Parse(c.ValueString)
                        ),
                    _listViewModel.BankNameToBank[BankName],
                    Note,
                    int.Parse(Limit),
                    LastDigits,
                    string.Join("/", [ExpiresMonth, ExpiresYear]),
                    SelectedColorHex,
                    CardName,
                    DateTime.Now,
                    _originalItem is null ? null : _originalItem.CardEntity.Id
                    )
                );

            OnCloseRequested?.Invoke(true); // Закрываем экран после сохранения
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
        partial void OnExpiresMonthChanged(string value) => IsDirty = true;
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
                if (!_listViewModel.MCCsNamesToIds.ContainsKey(category.Name.ToLowerInvariant()))
                    await _listViewModel.SaveMCCAsync(new MCCFromUI(category.Name, null));
            }

            return true;
        }

        private async Task<bool> ValidateAllFields()
        {
            var validationRes = await Task.Run(async () =>
            {
                // 1. Проверка банка
                if (string.IsNullOrWhiteSpace(BankName) || BankName == StartBankName)
                    return (false, "имя банка");
                if (string.IsNullOrWhiteSpace(CardName))
                    return (false, "имя карты");

                return (true, "");
            });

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
