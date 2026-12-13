using cashback_maui.Navigation;
using cashback_maui.Views.Listings.DiscountCardListing;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views;

namespace cashback_maui;

public partial class MainPage : ContentPage
{
    public readonly IContentManager ContentManager;
    private readonly CashbacksView _cashbacksView;
    private readonly DiscountsView _discountsView;
    private readonly PromotionView _promotionView;

    public MainPage(
        Func<ContentView, IContentManager> createContentManager,
        Func<IContentManager, CashbacksView> cashbacksViewFactory,
        Func<IContentManager, DiscountsView> discountsViewFactory,
        PromotionView promotionView)
    {
        InitializeComponent();

        ContentManager = createContentManager(ContentHost);

        // Присваиваем внедренные объекты
        _cashbacksView = cashbacksViewFactory(ContentManager);
        _discountsView = discountsViewFactory(ContentManager);
        _promotionView = promotionView;
        
        ContentManager.NavigationChanged += OnNavigationChanged;

        //Начальная вкладка
        ContentManager.SetRoot(_cashbacksView);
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
}
