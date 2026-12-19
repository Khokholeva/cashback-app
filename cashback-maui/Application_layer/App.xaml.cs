
using cashback_domain.Entities;
using cashback_infrastructure.DB.LocalDB;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;

namespace cashback_maui
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<App> _logger;

        public static Task? InitializationTask { get; private set; }

        public static event Action<string>? PendingNotificationNavigation;
        public static string? LaunchData;

        public App(IServiceProvider serviceProvider, ILogger<App> logger)
        {
            InitializeComponent();

            LocalNotificationCenter.Current.NotificationActionTapped += OnNotificationActionTapped;

            LaunchData = LocalNotificationCenter.LaunchNotificationDetails?.Request?.ReturningData;

            _serviceProvider = serviceProvider;
            _logger = logger;

            AppDomain.CurrentDomain.UnhandledException +=
                OnAppDomainUnhandledException;

            TaskScheduler.UnobservedTaskException +=
                OnUnobservedTaskException;

            AppDomain.CurrentDomain.FirstChanceException += OnFirstChanceException;

            Current!.Dispatcher.Dispatch(() =>
            {
            });

            RegisterPlatformSpecificExceptionHandlers();

            InitializationTask = InitializeDatabaseAsync();
        }

        private void OnNotificationActionTapped(NotificationActionEventArgs e)
        {
            var data = e.Request?.ReturningData;
            if (string.IsNullOrEmpty(data)) return;

            MainThread.BeginInvokeOnMainThread(() =>
                PendingNotificationNavigation?.Invoke(data));
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var sp = scope.ServiceProvider;

                await DatabaseInitializer.InitializeAsync();

                await sp.GetRequiredService<IMCCLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<IBankLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<IBankCardLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<IDiscountCardLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<IShopLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<IPromotionLocalRepository>()
                    .InitializeDBAsync(DatabaseInitializer.DatabasePath);

                await sp.GetRequiredService<ILocalMigrationManager>()
                    .ApplyAllMigrationsAsync(DatabaseInitializer.DatabasePath);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Database initialization failed");
                throw;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var mainPage = _serviceProvider.GetRequiredService<MainPage>();

            return new Window(mainPage);
        }

        private void OnAppDomainUnhandledException(
            object sender,
            UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Unhandled .NET exception. IsTerminating: {IsTerminating}",
                    e.IsTerminating);
            }
            else
            {
                _logger.LogCritical(
                    "Unhandled non-Exception object. IsTerminating: {IsTerminating}",
                    e.IsTerminating);
            }
        }

        private void OnFirstChanceException(
            object? sender,
            System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
        {
            // Только диагностика!
            System.Diagnostics.Debug.WriteLine(
                $"First chance exception: {e.Exception}");
        }

        private void OnUnobservedTaskException(
            object? sender,
            UnobservedTaskExceptionEventArgs e)
        {
            _logger.LogError(
                e.Exception,
                "Unobserved Task Exception");

            e.SetObserved();
        }

        private void RegisterPlatformSpecificExceptionHandlers()
        {
#if ANDROID
            Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (s, e) =>
            {
                _logger.LogError(e.Exception, "Android Unhandled Exception");
            };
#endif
        }
    }
}
