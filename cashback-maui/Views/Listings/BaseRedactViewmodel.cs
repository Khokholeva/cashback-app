using cashback_maui.Application_layer.Notifications;
using cashback_maui.Extensions;
using Plugin.LocalNotification;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings
{
    public abstract partial class BaseRedactViewmodel : ObservableObject
    {
        protected bool _isInitializing = true;
        protected bool _isRevertingNotificationToggle;
        [ObservableProperty] private bool areNotificationsEnabled;
        [ObservableProperty] private bool isDirty = false;
        protected readonly INotificationManager _notificationManager;
        public event Action<string>? ShowFillAllFieldsAlert;
        public event Action<string>? ScrollToFieldRequested;

        protected BaseRedactViewmodel(INotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        private async Task RequestNotificationPermissionAsync()
        {
            bool granted = true;

            // Проверяем разрешения на платформах,
            // поддерживаемых Plugin.LocalNotification.
            if (OperatingSystem.IsAndroid() || OperatingSystem.IsIOS())
            {
                granted = await LocalNotificationCenter.Current.AreNotificationsEnabled();

                if (!granted)
                {
                    await LocalNotificationCenter.Current.RequestNotificationPermission();

                    granted = await LocalNotificationCenter.Current.AreNotificationsEnabled();
                }
            }

            // Разрешение получено или платформа не требует
            // запроса через этот механизм.
            if (granted)
                return;

            // Пользователь отказал — возвращаем переключатель в false.
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                _isRevertingNotificationToggle = true;

                try
                {
                    AreNotificationsEnabled = false;
                }
                finally
                {
                    _isRevertingNotificationToggle = false;
                }
            });

            // Предлагаем открыть настройки.
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var page = Application.Current?.Windows.FirstOrDefault()?.Page;

                if (page is null)
                    return;

                bool goToSettings = await page.DisplayAlertAsync(
                    "Нужно разрешение",
                    "Без разрешения на уведомления напоминания не будут приходить.",
                    "Настройки",
                    "Отмена");

                if (goToSettings)
                    AppInfo.ShowSettingsUI();
            });
        }

        partial void OnAreNotificationsEnabledChanged(bool value)
        {
            if (_isInitializing || _isRevertingNotificationToggle)
                return;

            IsDirty = true;
            if (value)
                _ = RequestNotificationPermissionAsync();
        }

        protected void InvokeShowFillAllFieldsAlert(string fieldName)
        {
            ShowFillAllFieldsAlert?.Invoke(fieldName);
        }
        protected void InvokeScrollToFieldRequested(string fieldName)
        {
            ScrollToFieldRequested?.Invoke(fieldName);
        }
    }
}
