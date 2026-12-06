using cashback_maui.Navigation;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class RedactDiscountCardView : ContentView
{
	private readonly IContentManager ContentManager;
    private readonly Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> CreateWatchView;
    private readonly DiscountCardListViewModel ViewModel;

    //Ещё TopPanel добавь

    public RedactDiscountCardView(
		IContentManager contentManager, 
		Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView, 
		DiscountCardListViewModel viewModel)
	{
		InitializeComponent();
	}


    public RedactDiscountCardView(
    IContentManager contentManager,
    Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView,
    DiscountCardListViewModel viewModel,
    DiscountCardListItem fillData)
    {
        InitializeComponent();

        // Тут как в первом, но ещё заполни поля данными из fillData, к базе обращайся через viewModel, там есть все необходимые методы
    }
}