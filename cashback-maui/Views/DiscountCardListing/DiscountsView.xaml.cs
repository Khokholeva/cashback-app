using cashback_domain.Entities;
using cashback_maui.Views.DiscountCardListing;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views;

public partial class DiscountsView : ListingContentView
{
    private IDiscountCardLocalRepository localRepo;
    private DiscountCardListViewModel viewModel;

    public DiscountsView(IDiscountCardLocalRepository localRepo, TopPanelRoot topPanel) : base(topPanel)
    {
        InitializeComponent();
        this.localRepo = localRepo;
        viewModel = new DiscountCardListViewModel(localRepo);
    }

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        throw new NotImplementedException();
    }
}