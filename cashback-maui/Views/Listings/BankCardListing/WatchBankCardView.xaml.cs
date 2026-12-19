using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class WatchBankCardView : ContentView, IAppearable
{
    private readonly IContentManager _contentManager;
    private readonly BankCardListItem _fillData;
    private readonly BankCardListViewModel _listViewModel;
    private readonly Func<IContentManager, BankCardListItem, RedactBankCardView> _createRedactView;
    private readonly TopPanelCard _topPanel;
    private readonly WatchBankCardViewModel _viewModel;

    public WatchBankCardView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        BankCardListViewModel listViewModel,
        BankCardListItem fillData,
        Func<BankCardListItem, WatchBankCardViewModel> createViewModel,
        Func<IContentManager, BankCardListItem, RedactBankCardView> createRedactView)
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
        topPanel.Title = fillData.CardEntity.Name;

        topPanel.BackButtonClicked += (s, e) => _contentManager.GoBack();

        topPanel.EditAction = () =>
        {
            var redactView = _createRedactView(_contentManager, _fillData);
            _contentManager.ReplaceSub(redactView);
        };

        topPanel.DeleteAction = async () =>
        {
            if (_fillData.CardEntity.Id is int id)
            {
                await _listViewModel.DeleteByIDAsync(id);
                _contentManager.GoBack();
            }
        };
    }

    public void OnAppear() { }
    public void OnDisappear() { }
}