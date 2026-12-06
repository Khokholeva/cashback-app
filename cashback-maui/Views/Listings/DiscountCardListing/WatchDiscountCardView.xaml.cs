using cashback_maui.Navigation;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class WatchDiscountCardView : ContentView
{
    private readonly IContentManager ContentManager; // Создаётся в рантайме

	private readonly Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> createRedactView; //Создать Redact с заполненными данными, передаётся через DI

    public WatchDiscountCardView(
		IContentManager contentManager, 
		Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> createRedactView,
        DiscountCardListItem fillData)
	{
		// Заполни поля данными из fillData
		InitializeComponent();
	}
}