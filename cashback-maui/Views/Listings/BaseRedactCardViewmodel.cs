using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using cashback_domain.Entities;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.EntitiesFromUI;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings
{
    public abstract partial class BaseRedactCardViewmodel : BaseRedactViewmodel
    {
        public event Action<string>? ShowFillAllFieldsAlert;
        public event Action<int>? ScrollToCategoryRequested;
        public event Action<string>? ScrollToFieldRequested;
        public ObservableCollection<CategoryListItem> Categories { get; } = [];

        [ObservableProperty]
        private int selectedDay = 1;

        [ObservableProperty]
        private TimeSpan selectedTime = new TimeSpan(12, 0, 0);
        partial void OnSelectedDayChanged(int value) => IsDirty = true;
        partial void OnSelectedTimeChanged(TimeSpan value) => IsDirty = true;

        protected BaseRedactCardViewmodel(INotificationManager notificationManager) : base(notificationManager)
        {
        }

        protected async Task<bool> CheckAndAddCategories()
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
                {
                    Categories.Remove(category);
                    continue;
                }

                // 4. Если категории нет в базе
                if (!MCCsNamesToIDs.ContainsKey(category.Name))
                    await SaveMCCAsync(new MCCFromUI(category.Name, null));
            }

            return true;
        }

        protected abstract Task SaveMCCAsync(IMCCEntity entity);
        protected abstract IReadOnlyDictionary<string, int> MCCsNamesToIDs {  get; }

        protected void InvokeShowFillAllFieldsAlert(string fieldName)
        {
            ShowFillAllFieldsAlert?.Invoke(fieldName);
        }

        protected void InvokeScrollToCategoryRequested(int categoryIndex)
        {
            ScrollToCategoryRequested?.Invoke(categoryIndex);
        }

        protected void InvokeScrollToFieldRequested(string fieldName)
        {
            ScrollToFieldRequested?.Invoke(fieldName);
        }
        protected async void ScheduleNotification<T>(TimeSpan? previousNotification, int? previousNotificationDay, T entity)
            where T : INotificationEntity<int?>
        {
            if (previousNotification != (AreNotificationsEnabled ? SelectedTime : null) ||
        previousNotificationDay != (AreNotificationsEnabled ? SelectedDay : null)) //// 0
            {
                System.Diagnostics.Debug.WriteLine("[Save] notifications changed, rescheduling...");

                if (entity is IDiscountCardEntity discountCard)
                {
                    if (previousNotification is not null)
                        await _notificationManager.CancelDiscountCardNotifications(discountCard);

                    if (AreNotificationsEnabled)
                        await _notificationManager.ScheduleDiscountCardNotification(discountCard);
                }

                else if (entity is IBankCardEntity bankCard)
                {
                    if (previousNotification is not null)
                        await _notificationManager.CancelBankCardNotifications(bankCard);

                    if (AreNotificationsEnabled)
                        await _notificationManager.ScheduleBankCardNotification(bankCard);
                }

                else if (entity is IPromotionEntity promotion)
                {
                    if (previousNotification is not null)
                        await _notificationManager.CancelPromotionNotifications(promotion);

                    if (AreNotificationsEnabled)
                        await _notificationManager.SchedulePromotionNotifications(promotion);
                }
            }
        }
    }
}
