using cashback_maui.Navigation;
using cashback_maui.Views.Loading;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class PromotionView : ListingContentView
{

    private PromotionViewModel ViewModel;
    private IContentManager ContentManager;
    private bool _isLoaded;

    public PromotionView(TopPanelRoot topPanel, PromotionViewModel viewModel, IContentManager contentManager) : base(topPanel)
    {
        ViewModel = viewModel;
        ContentManager = contentManager;
        BindingContext = ViewModel;
    }

    public override void OnPlusButtonClicked(object sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    public override void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ViewModel.ApplyFilter(e.NewTextValue);
    }

    public override async void OnAppear()
    {
        if (_isLoaded) return;

        LoadingView.IsVisible = true;
        CardsListView.IsVisible = false;

        await Task.Delay(50);

        try
        {
            await ViewModel.LoadAsync();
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

    private async void OnStatusCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox checkBox ||
            checkBox.BindingContext is not PromoCodeListItem item)
            return;

        // Защита от повторного вызова при обновлении BindingContext.
        if (item.PromotionEntity.IsUsed == e.Value)
            return;

        await ViewModel.ChangePromocodeIsUsed(item);
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not PromoCodeListItem item)
            return;

        await Clipboard.Default.SetTextAsync(
            item.PromotionEntity.Code);
    }
}