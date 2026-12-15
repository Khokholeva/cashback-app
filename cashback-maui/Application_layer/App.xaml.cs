using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace cashback_maui
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<App> _logger;

        public static Task? InitializationTask { get; private set; }

        public App(IServiceProvider serviceProvider, ILogger<App> logger)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _logger = logger;

            AppDomain.CurrentDomain.UnhandledException += OnAppDomainUnhandledException;

            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            InitializationTask = Task.Run(async () =>
            {
                using (var scope = _serviceProvider.CreateScope())
                {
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
                }
            }
            );

            RegisterPlatformSpecificExceptionHandlers();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var mainPage = _serviceProvider.GetRequiredService<MainPage>();

            return new Window(mainPage);
        }

        private void OnAppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            _logger.LogCritical(ex, "AppDomain Unhandled Exception");
        }

        private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved();
            _logger.LogError(e.Exception, "Unobserved Task Exception");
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