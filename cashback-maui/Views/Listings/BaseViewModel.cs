using CommunityToolkit.Mvvm.ComponentModel; // Если используете ToolKit
// Или используйте свой INotifyPropertyChanged, если его нет

namespace cashback_maui.Views
{
    public abstract partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        public bool IsNotBusy => !IsBusy;

        [ObservableProperty]
        private string? errorMessage;

        protected string CurrentFilter = string.Empty;

        // Метод-обертка для безопасного выполнения
        protected async Task ExecuteSafelyAsync(Func<Task> operation, string errorText = "Ошибка операции")
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                ErrorMessage = null;
                await operation();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"[{errorText}] {ex}";

                // Здесь можно писать в лог (через DI)
                System.Diagnostics.Debug.WriteLine(ErrorMessage);

                // Показываем ошибку пользователю (через MainThread, так как мы можем быть не в UI-потоке)
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    var page = Application.Current?.Windows[0].Page;
                    if (page != null)
                        await page.DisplayAlertAsync("Ошибка", ErrorMessage, "OK");
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        public abstract Task LoadAsync();

        public abstract void ApplyFilter(string filter);
    }
}