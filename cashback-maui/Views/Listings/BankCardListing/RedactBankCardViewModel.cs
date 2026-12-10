using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public partial class RedactBankCardViewModel : ObservableObject
    {
        private readonly BankCardListViewModel _listViewModel;
        private readonly BankCardListItem? _originalItem; // null, если создаем новую

        [ObservableProperty]
        private string bankName = "Выберите банк";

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
        public event Action? OnCloseRequested;
        public event Action? OnEditCategoriesRequested;
        [ObservableProperty]
        private bool isDirty = false;

        public RedactBankCardViewModel(BankCardListViewModel listViewModel, BankCardListItem? fillData)
        {
            _listViewModel = listViewModel;
            _originalItem = fillData;

            if (fillData != null)
            {
                // Заполняем поля, если редактируем существующую карту
                BankName = fillData.CardEntity.Bank.Name;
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

                // AreNotificationsEnabled = ... (если есть)
            }
        }

        [RelayCommand]
        private void EditCategories()
        {
            OnEditCategoriesRequested?.Invoke();
        }

        [RelayCommand]
        private async Task Save()
        {
            // TODO: Валидация данных и сохранение в БД через _listViewModel.SaveAsync()
            // Здесь нужно создать или обновить IBankCardEntity

            OnCloseRequested?.Invoke(); // Закрываем экран после сохранения
        }

        [RelayCommand]
        private void Cancel()
        {
            OnCloseRequested?.Invoke();
        }

        // CommunityToolkit.Mvvm автоматически вызывает эти методы при изменении свойств
        partial void OnLastDigitsChanged(string value) => IsDirty = true;
        partial void OnExpiresMonthChanged(string value) => IsDirty = true;
        partial void OnExpiresYearChanged(string value) => IsDirty = true;
        partial void OnSelectedColorHexChanged(string value) => IsDirty = true;
        partial void OnNoteChanged(string value) => IsDirty = true;
        partial void OnLimitChanged(string value) => IsDirty = true;
        partial void OnAreNotificationsEnabledChanged(bool value) => IsDirty = true;
    }

}
