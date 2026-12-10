using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class RedactDiscountCardView : ContentView
{
	private readonly IContentManager ContentManager;
    private readonly Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> CreateWatchView;
    private readonly DiscountCardListViewModel ViewModel;
    private readonly TopPanelCard TopPanel;

    public RedactDiscountCardView(
    TopPanelCard topPanel,
    IContentManager contentManager,
    Func<IContentManager, DiscountCardListItem?, WatchDiscountCardView> createWatchView,
    DiscountCardListViewModel viewModel,
    DiscountCardListItem? fillData)
    {
        InitializeComponent();

        TopPanel = topPanel;
        ContentManager = contentManager;
        CreateWatchView = createWatchView;
        ViewModel = viewModel;

        TopPanel.Title = fillData == null
            ? "Добавить карту лояльности"
            : "Изменить карту лояльности";

        TopPanelHost.Content = topPanel;
        
        if (fillData != null)
        {
            var card = fillData.CardEntity;
            var shop = ViewModel.GetCardShopInfo(card);
        }
        // Тут как в первом, но ещё заполни поля данными из fillData, к базе обращайся через viewModel, там есть все необходимые методы
    }
}