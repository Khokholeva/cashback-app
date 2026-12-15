using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class WatchDiscountCardView : ContentView, IAppearable
{
    private readonly IContentManager _contentManager;
    private readonly DiscountCardListItem _fillData;
    private readonly DiscountCardListViewModel _listViewModel;
    private readonly Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> _createRedactView;
    private readonly WatchDiscountCardViewModel _viewModel;
    private readonly TopPanelCard _topPanel;
    private readonly Func<WatchDiscountCardViewModel, BarcodeFullscreenPopup> _createBarcodePopup;

    private float _originalBrightness;

    public WatchDiscountCardView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        DiscountCardListViewModel listViewModel,
        Func<DiscountCardListItem, WatchDiscountCardViewModel> createWatchViewModel,
        Func<IContentManager, DiscountCardListItem, RedactDiscountCardView> createRedactView,
        DiscountCardListItem fillData,
        Func<WatchDiscountCardViewModel, BarcodeFullscreenPopup> createBarcodePopup)
    {
        InitializeComponent();

        _contentManager = contentManager;
        _listViewModel = listViewModel;
        _createRedactView = createRedactView;
        _fillData = fillData;
        _topPanel = topPanel;
        _createBarcodePopup = createBarcodePopup;

        // 1. Настраиваем ViewModel
        _viewModel = createWatchViewModel(fillData);
        BindingContext = _viewModel;

        // 2. Настраиваем верхнюю панель
        TopPanelHost.Content = topPanel;
        _topPanel.Title = fillData.CardEntity.Name;

        _topPanel.BackButtonClicked += (s, e) => _contentManager.GoBack();

        _topPanel.EditAction = () =>
        {
            var redactView = _createRedactView(_contentManager, _fillData);
            _contentManager.ReplaceSub(redactView);
        };

        _topPanel.DeleteAction = async () =>
        {
            await _listViewModel.DeleteByIDAsync(_fillData.CardEntity.Id!.Value);
            _contentManager.GoBack();
        };
    }

    // --- Управление яркостью при показе/скрытии экрана ---
    public void OnAppear()
    {
        if (!_viewModel.HasBarcode) return;

        // Сохраняем текущую яркость и ставим 100%
#if ANDROID
        var window = Platform.CurrentActivity.Window;
        _originalBrightness = window.Attributes.ScreenBrightness;
        window.Attributes.ScreenBrightness = 1.0f;
        window.AddFlags(Android.Views.WindowManagerFlags.KeepScreenOn);
#endif
    }

    public void OnDisappear()
    {
        if (!_viewModel.HasBarcode) return;

        // Возвращаем яркость обратно
#if ANDROID
        var window = Platform.CurrentActivity.Window;
        window.Attributes.ScreenBrightness = _originalBrightness;
        window.ClearFlags(Android.Views.WindowManagerFlags.KeepScreenOn);
#endif
    }

    // --- Обработка клика по штрихкоду ---
    private async void OnBarcodeTapped(object sender, TappedEventArgs e)
    {
        if (!_viewModel.HasBarcode) return;

        var parentPage = this.FindParent<Page>();
        if (parentPage != null)
        {
            var popup = _createBarcodePopup(_viewModel);
            await parentPage.ShowPopupAsync(popup);
        }
    }
}