using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class WatchPromocodeView : ContentView, IAppearable
{
    private readonly IContentManager _contentManager;
    private readonly PromoCodeListItem _fillData;
    private readonly PromotionViewModel _listViewModel;
    private readonly Func<IContentManager, PromoCodeListItem, RedactPromocodeView> _createRedactView;
    private readonly TopPanelCard _topPanel;
    private readonly WatchPromocodeViewModel _viewModel;

    public WatchPromocodeView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        PromotionViewModel listViewModel,
        PromoCodeListItem fillData,
        Func<PromoCodeListItem, WatchPromocodeViewModel> createViewModel,
        Func<IContentManager, PromoCodeListItem, RedactPromocodeView> createRedactView)
    {
        InitializeComponent();

        _contentManager = contentManager;
        _listViewModel = listViewModel;
        _fillData = fillData;
        _createRedactView = createRedactView;
        _topPanel = topPanel;

        _viewModel = createViewModel(fillData);
        BindingContext = _viewModel;

        TopPanelHost.Content = topPanel;
        topPanel.Title = fillData.PromotionEntity.Name;

        topPanel.BackButtonClicked += (s, e) => _contentManager.GoBack();

        topPanel.EditAction = () =>
        {
            var redactView = _createRedactView(_contentManager, _fillData);
            _contentManager.ReplaceSub(redactView);
        };

        topPanel.DeleteAction = async () =>
        {
            if (_fillData.PromotionEntity.Id is int id)
            {
                await _listViewModel.DeleteByIDAsync(id);
                _contentManager.GoBack();
            }
        };
    }

    public void OnAppear() { }
    public void OnDisappear() { }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(_viewModel.Code);

        if (sender is Button button)
        {
            var original = button.Text;
            var origColor = button.TextColor;
            button.Text = "✓";
            button.TextColor = Color.FromArgb("#2E7D32");

            await Task.Delay(1200);

            button.Text = original;
            button.TextColor = origColor;
        }

        SemanticScreenReader.Announce("Промокод скопирован");
    }
}