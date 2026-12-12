using cashback_domain.Entities;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.DiscountCardListing;
using cashback_maui.Views.Listings;
using cashback_maui.Views.TopPanel;
using Microsoft.Extensions.DependencyInjection;

namespace cashback_maui.Views.Listings.DiscountCardListing;
public partial class DiscountsView : ListingContentView
{
    private readonly DiscountCardListViewModel viewModel;
    private readonly IContentManager contentManager;
    private readonly Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView;
    private readonly Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> addView;

    private bool _isLoaded = false; // Защита от повторной загрузки

    public DiscountsView(
        TopPanelRoot topPanel,
        DiscountCardListViewModel viewModel,
        IContentManager contentManager,
        Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView,
        Func<IContentManager, DiscountCardListItem?, RedactDiscountCardView> addView)
        : base(topPanel)
    {
        InitializeComponent();

        TopPanelHost.Content = topPanel;

        this.viewModel = viewModel;
        this.contentManager = contentManager;
        this.addView = addView;
        this.createWatchView = createWatchView;

        BindingContext = viewModel;
    }

    public override async void OnAppear()
    {
        if (_isLoaded) return;

        LoadingView.IsVisible = true;
        CardsListView.IsVisible = false;

        await Task.Delay(50);

        try
        {
            await viewModel.LoadAsync();
            _isLoaded = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
        finally
        {
            LoadingView.IsVisible = false;
            CardsListView.IsVisible = true;
        }
    }

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        viewModel.ApplyFilter(e.NewTextValue);
    }

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        var createAddView = addView(contentManager, null);
        contentManager.NavigateTo(createAddView);
    }

    public void OnDisappear()
    {
        // Если нужно что-то очищать при уходе с экрана, делайте это тут
    }

    public void OnCardTapped(object sender, EventArgs e)
    {
        if (sender is TapGestureRecognizer recognizer &&
            recognizer.BindingContext is DiscountCardListItem tappedCard)
        {
            var watchView = createWatchView(contentManager, tappedCard);
            contentManager.NavigateTo(watchView);
        }
    }
}