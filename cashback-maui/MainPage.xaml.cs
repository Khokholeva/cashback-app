using cashback_infrastructure.Analytics;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.Listings.DiscountCardListing;
using cashback_maui.Views.Listings.Promocodes;
using cashback_maui.Views.Loading;
using Plugin.LocalNotification;

namespace cashback_maui;

public partial class MainPage : ContentPage
{
    public readonly IContentManager ContentManager;
    private readonly CashbacksView _cashbacksView;
    private readonly DiscountsView _discountsView;
    private readonly LoadingView _loading;
    private bool IsAppInitialized = false;
    private readonly PromotionView _promotionView;
    private readonly INotificationManager _notificationManager;
    private bool _metricsStarted = false;
    private readonly IServiceProvider _serviceProvider;
    private string? _pendingNotificationData;
    private bool _launchNotificationProcessed = false;
    public MainPage(
        IServiceProvider serviceProvider,
        Func<ContentView, IContentManager> createContentManager,
        Func<IContentManager, CashbacksView> cashbacksViewFactory,
        Func<IContentManager, DiscountsView> discountsViewFactory,
        LoadingView loading,
        Func<IContentManager, PromotionView> promotionViewFactory,
        INotificationManager notificationManager)
    {
        InitializeComponent();

        ContentManager = createContentManager(ContentHost);
        _serviceProvider = serviceProvider;

        // Присваиваем внедренные объекты
        _cashbacksView = cashbacksViewFactory(ContentManager);
        _discountsView = discountsViewFactory(ContentManager);
        _loading = loading;
        _promotionView = promotionViewFactory(ContentManager);
        _notificationManager = notificationManager;

        ContentManager.NavigationChanged += OnNavigationChanged;

        App.PendingNotificationNavigation += OnPendingNotificationNavigation;
    }

    private static string GetOrCreateInstanceId()
    {
        const string key = "metrics_instance_id";
        var id = Preferences.Default.Get(key, string.Empty);
        if (string.IsNullOrEmpty(id))
        {
            id = Guid.NewGuid().ToString("N");
            Preferences.Default.Set(key, id);
        }
        return id;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Защита от повторного вызова при возврате на страницу
        if (IsAppInitialized) return;

        ContentManager.SetRoot(_loading);
        BottomNavigation.IsVisible = false;

        try
        {
            // Ждем, пока App.OnStart завершит инициализацию БД
            if (App.InitializationTask != null)
            {
                await App.InitializationTask;
            }

            await _notificationManager.RescheduleAllNotificationsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка запуска", $"Не удалось загрузить базу данных: {ex.Message}", "ОК");
        }

        if (!_metricsStarted)
        {
            try
            {
                MetricCounters.EnsureInitialized();
                var metrics = _serviceProvider.GetRequiredService<MetricCounters>();
                var pusher = _serviceProvider.GetRequiredService<MetricsPusherService>();
                pusher.Start(GetOrCreateInstanceId());
                _metricsStarted = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MetricsPush] не удалось запустить: {ex}");
            }
        }

        var navigated = false;

        // 1. Холодный старт
        if (!_launchNotificationProcessed)
        {
            _launchNotificationProcessed = true;

            var launchDetails = LocalNotificationCenter.LaunchNotificationDetails;

            if (launchDetails?.DidNotificationLaunchApp == true)
            {
                var data = launchDetails.Request?.ReturningData;

                if (!string.IsNullOrWhiteSpace(data))
                    navigated = await TryNavigateFromNotificationDataAsync(data);
            }
        }

        // 2. Горячий тап, пришедший пока шла инициализация
        if (_pendingNotificationData is not null)
        {
            var data = _pendingNotificationData;
            _pendingNotificationData = null;
            if (!navigated)
                navigated = await TryNavigateFromNotificationDataAsync(data);
        }

        // 3. Фолбэк — если уведомления не было или данные невалидны
        if (!navigated)
        {
            ContentManager.ReplaceRoot(_cashbacksView);
        }

        IsAppInitialized = true;
    }

    //Переключение вкладок
    private void OnCashbacksClicked(object sender, EventArgs e)
    {
        ContentManager.SetRoot(_cashbacksView);
    }

    private void OnDiscountsClicked(object sender, EventArgs e)
    {
        ContentManager.SetRoot(_discountsView);
    }

    private void OnPromotionClicked(object sender, EventArgs e)
    {
        ContentManager.SetRoot(_promotionView);
    }


    //Обновление нижней навигации
    private void OnNavigationChanged(object? sender, EventArgs e)
    {
        bool isRoot = ContentManager.IsAtRoot;

        //На подвкладках нижнее меню скрыто
        BottomNavigation.IsVisible = isRoot;

        //Выделение активной вкладки
        CashbackIndicator.IsVisible =
            ReferenceEquals(ContentManager.CurrentRoot, _cashbacksView);

        DiscountIndicator.IsVisible =
            ReferenceEquals(ContentManager.CurrentRoot, _discountsView);

        PromotionIndicator.IsVisible =
            ReferenceEquals(ContentManager.CurrentRoot, _promotionView);

        //Цвет иконок
        CashbackIcon.Source = CashbackIndicator.IsVisible
            ? "cashback_cards_light.svg"
            : "cashback_cards_dark.svg";

        DiscountIcon.Source = DiscountIndicator.IsVisible
            ? "discount_cards_light.svg"
            : "discount_cards_dark.svg";

        PromotionIcon.Source = PromotionIndicator.IsVisible
            ? "promotion_light.svg"
            : "promotion_dark.svg";
    }

    //Системная кнопка Android Back
    protected override bool OnBackButtonPressed()
    {
        // Получаем текущее активное представление из вашего менеджера
        var currentView = ContentManager.Current;

        if (currentView is LoadingView)
            return true;

        // Если текущее представление умеет перехватывать кнопку "Назад"
        if (currentView is IBackButtonInterceptor interceptor)
        {
            // Запускаем асинхронную логику
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Спрашиваем у View, можно ли выходить
                bool handled = await interceptor.OnBackButtonPressedAsync();

                if (!handled)
                {
                    // Если View сказал "можно", вызываем стандартный GoBack
                    ContentManager.GoBack();
                }
                // Если handled == true, значит View сам показал диалог и отменил выход
            });

            return true; // Говорим системе: "Мы сами разберемся, не закрывай приложение"
        }

        // Если текущее представление не умеет перехватывать, работает стандартная логика:
        if (ContentManager.GoBack())
        {
            return true;
        }

        return base.OnBackButtonPressed();
    }

    private async void OnPendingNotificationNavigation(string data)
    {
        if (string.IsNullOrEmpty(data)) return;

        // Приложение ещё не инициализировано — придержим до конца OnAppearing
        if (!IsAppInitialized)
        {
            _pendingNotificationData = data;
            return;
        }

        await MainThread.InvokeOnMainThreadAsync(async () =>
            await TryNavigateFromNotificationDataAsync(data));
    }

    private async Task<bool> TryNavigateFromNotificationDataAsync(string data)
    {
        var splitData = data.Split(';');
        if (splitData.Length < 2 || !int.TryParse(splitData[1], out var id))
        {
            SemanticScreenReader.Announce("Не удалось открыть предмет уведомления");
            return false;
        }

        switch (splitData[0])
        {
            case "bankcard":
                ContentManager.ReplaceRoot(_cashbacksView);
                await _cashbacksView.OpenByIdAsync(id);
                return true;

            case "promocode":
                ContentManager.ReplaceRoot(_promotionView);
                await _promotionView.OpenByIdAsync(id);
                return true;

            case "discountcard":
                ContentManager.ReplaceRoot(_discountsView);
                await _discountsView.OpenByIdAsync(id);
                return true;

            default:
                return false;
        }
    }
}
