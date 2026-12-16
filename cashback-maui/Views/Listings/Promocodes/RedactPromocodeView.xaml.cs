using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class RedactPromocodeView : ContentView, IBackButtonInterceptor
{
    private readonly IContentManager _contentManager;
    private readonly PromotionViewModel _listViewModel;
    private readonly RedactPromocodeViewModel _viewModel;
    private readonly Func<IEnumerable<string>, string, bool, CategoryPickerPopup> _createPickerPopup;
    private readonly Func<IContentManager, PromoCodeListItem, WatchPromocodeView> _createWatchView;

    public const string ShopDefault = "Другой";

    public RedactPromocodeView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        PromotionViewModel listViewModel,
        PromoCodeListItem? fillData,
        Func<PromoCodeListItem?, RedactPromocodeViewModel> createViewModel,
        Func<IEnumerable<string>, string, bool, CategoryPickerPopup> createPickerPopup,
        Func<IContentManager, PromoCodeListItem, WatchPromocodeView> createWatchView)
    {
        InitializeComponent();

        _contentManager = contentManager;
        _listViewModel = listViewModel;
        _createPickerPopup = createPickerPopup;
        _createWatchView = createWatchView;
        _viewModel = createViewModel(fillData);

        TopPanelHost.Content = topPanel;
        topPanel.Title = fillData is null
            ? "Добавить новый промокод"
            : "Изменить промокод";

        topPanel.BackButtonClicked += async (s, e) => TryCloseAsync(null);

        if (fillData?.PromotionEntity.Id is int id)
        {
            topPanel.DeleteAction = async () =>
            {
                await _listViewModel.DeleteByIDAsync(id);
                _contentManager.GoBack();
            };
        }

        _viewModel.OnCloseRequested += item => TryCloseAsync(item);

        _viewModel.ShowFillAllFieldsAlert += async fieldName =>
        {
            var page = this.FindParent<Page>();
            if (page != null)
            {
                await page.DisplayAlertAsync(
                    "Заполните все поля!",
                    $"У вас не заполнено обязательное поле: {fieldName}!",
                    "ОК");
            }
        };

        _viewModel.ScrollToFieldRequested += fieldName =>
        {
            Dispatcher.StartTimer(TimeSpan.FromMilliseconds(200), () =>
            {
                if (fieldName == "название промокода")
                    PromoNameEntry.Focus();
                else if (fieldName == "промокод")
                    CodeEntry.Focus();
                return false;
            });
        };

        BindingContext = _viewModel;
    }

    // Логика как в RedactDiscountCardView.GoBack:
    //   сохранённый item -> заменяем текущий подэкран на Watch;
    //   отмена / системный Back -> обычный GoBack с проверкой на несохранённые данные.
    private async void TryCloseAsync(PromoCodeListItem? item)
    {
        if (item is not null)
        {
            _contentManager.ReplaceSub(_createWatchView(_contentManager, item));
            return;
        }

        if (!await OnBackButtonPressedAsync())
            _contentManager.GoBack();
    }

    public async Task<bool> OnBackButtonPressedAsync()
    {
        if (!_viewModel.IsDirty)
            return false;

        var page = this.FindParent<Page>();
        if (page != null)
        {
            bool confirm = await page.DisplayAlertAsync(
                "Несохраненные данные",
                "Вы уверены, что хотите выйти без сохранения?",
                "Да, выйти",
                "Отмена");

            if (confirm)
                return false;
        }

        return true;
    }

    private async void OnShopClicked(object sender, TappedEventArgs e)
    {
        var parentPage = this.FindParent<Page>();
        if (parentPage == null) return;

        var shopNames = _listViewModel.NameToShop.Keys;
        var result = await parentPage.ShowPopupAsync<string>(
            _createPickerPopup(shopNames, ShopDefault, false));

        if (result.Result is not null)
            _viewModel.ShopName = result.Result;
    }
}