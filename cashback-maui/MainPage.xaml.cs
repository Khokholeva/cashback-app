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
    private readonly MenuView _menuView;

    public MainPage(
        Func<ContentView, IContentManager> createContentManager,
        Func<IContentManager, CashbacksView> cashbacksViewFactory,
        Func<IContentManager, DiscountsView> discountsViewFactory,
        MenuView menuView)
    {
        InitializeComponent();

        ContentManager = createContentManager(ContentHost);

        // Присваиваем внедренные объекты
        _cashbacksView = cashbacksViewFactory(ContentManager);
        _discountsView = discountsViewFactory(ContentManager);
        _menuView = menuView;
        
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

    private void OnMenuClicked(object sender, EventArgs e)
    {
        ContentManager.SetRoot(_menuView);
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

        MenuIndicator.IsVisible =
            ReferenceEquals(ContentManager.CurrentRoot, _menuView);

        //Цвет иконок
        CashbackIcon.Source = CashbackIndicator.IsVisible
            ? "cashback_cards_light.svg"
            : "cashback_cards_dark.svg";

        DiscountIcon.Source = DiscountIndicator.IsVisible
            ? "discount_cards_light.svg"
            : "discount_cards_dark.svg";

        MenuIcon.Source = MenuIndicator.IsVisible
            ? "menu_light.svg"
            : "menu_dark.svg";
    }

    //Системная кнопка Android Back
    protected override bool OnBackButtonPressed()
    {
        if (ContentManager.GoBack())
            return true;

        return base.OnBackButtonPressed();
    }
}
