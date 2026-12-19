using cashback_maui.Application_layer.Notifications; //// 0
using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class RedactBankCardView : ContentView, IBackButtonInterceptor
{
    private readonly INotificationManager _notificationManager; //// 0
    private readonly IContentManager _contentManager;
    private readonly BankCardListViewModel _cardViewModel;
    private readonly RedactBankCardViewModel _viewModel;
    private readonly Func<string, ColorPickerPopup> _colorPickerPopupFactory;
    private readonly Func<IEnumerable<string>, string, bool, CategoryPickerPopup> CreateCategoryPickerPopup;
    private readonly TopPanelCard _topPanel;
    public const string BankDefault = "Другой";
    private readonly Func<IContentManager, BankCardListItem, WatchBankCardView> _createWatchView;

    public RedactBankCardView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        BankCardListViewModel cardViewModel,
        BankCardListItem? fillData,
        Func<string, ColorPickerPopup> colorPickerPopupFactory,
        INotificationManager notificationManager,
        Func<IEnumerable<string>, string, bool, CategoryPickerPopup> createCategoryPickerPopup,
        Func<BankCardListItem?, RedactBankCardViewModel> createRedactViewModel,
        Func<IContentManager, BankCardListItem, WatchBankCardView> createWatchView)
    {
        InitializeComponent();

        _topPanel = topPanel;
        CreateCategoryPickerPopup = createCategoryPickerPopup;
        _colorPickerPopupFactory = colorPickerPopupFactory;
        _contentManager = contentManager;
        _viewModel = createRedactViewModel(fillData);
        _cardViewModel = cardViewModel;
        BindingContext = _viewModel;
        _notificationManager = notificationManager; //// 0
        _createWatchView = createWatchView;

        TopPanelHost.Content = topPanel;
        topPanel.Title = fillData is null
            ? "Добавить банковскую карту"
            : "Изменить банковскую карту";

        topPanel.BackButtonClicked += async (s, e) => await TryCloseAsync(null);

        if (fillData is not null)
        {
            topPanel.DeleteAction = async () =>
            {
                if (fillData.CardEntity.Id is int id)
                {
                    await cardViewModel.DeleteByIDAsync(id);
                    _contentManager.GoBack();
                }
            };
        }

        _viewModel.OnCloseRequested += async savedCard => await TryCloseAsync(savedCard);

        _viewModel.ShowFillAllFieldsAlert += async fieldName =>
        {
            var page = this.Parent.FindParent<Page>();

            if (page != null)
            {
                await page.DisplayAlertAsync(
                    "Заполните все поля!",
                    $"У вас не заполено обязательное поле {fieldName}!",
                    "ОК"
                    );
            }


        };


        _viewModel.ScrollToFieldRequested += (fieldName) =>
        {
            // 1. Прокручиваем CollectionView в самое начало (где находится наша форма)
            // Так как форма в Header, индекс 0 прокрутит экран наверх
            MainCollectionView.ScrollTo(0, position: ScrollToPosition.Start, animate: true);

            // 2. Ставим фокус в нужное поле (опционально)
            // Небольшая задержка нужна, чтобы анимация скролла началась и элементы обновили свои координаты
            Dispatcher.StartTimer(TimeSpan.FromMilliseconds(200), () =>
            {
                if (fieldName == "имя карты")
                {
                    CardNameEntry.Focus();
                }
                else if (fieldName == "имя банка")
                {
                    // На некоторых платформах Picker.Focus() может не открывать список, 
                    // но он хотя бы подсветит элемент
                    BankSelectorBorder.Focus();
                }
                else if (fieldName == "год истечения срока годности")
                    YearEntry.Focus();
                else if (fieldName == "месяц истечения срока годности")
                    MonthEntry.Focus();
                return false; // Таймер срабатывает один раз
            });
        };

        _viewModel.ScrollToCategoryRequested += (index) =>
        {
            // index - это порядковый номер категории из коллекции Categories
            MainCollectionView.ScrollTo(index, position: ScrollToPosition.Center, animate: true);
        };
    }

    private async Task TryCloseAsync(BankCardListItem? savedCard)
    {
        if (savedCard is not null)
        {
            _contentManager.ReplaceSub(_createWatchView(_contentManager, savedCard));
            return;
        }

        if (!await OnBackButtonPressedAsync())
            _contentManager.GoBack();
    }

    private async void OnPickColorClicked(object sender, EventArgs e)
    {
        // 1. Создаем Popup, передавая ему текущий цвет
        var popup = _colorPickerPopupFactory(_viewModel.SelectedColorHex);

        // 2. Находим родительскую страницу, чтобы вызвать ShowPopupAsync
        var parentPage = this.FindParent<Page>();

        if (parentPage != null)
        {
            // 3. Показываем Popup и ждем результата
            var result = await parentPage.ShowPopupAsync<string>(popup);

            // 4. Если пользователь выбрал цвет (и не нажал Отмена)
            if (result.Result is string selectedColorHex && !string.IsNullOrEmpty(selectedColorHex))
            {
                // Обновляем свойство во ViewModel. 
                // Благодаря [ObservableProperty] UI обновится автоматически.
                _viewModel.SelectedColorHex = selectedColorHex;
            }
        }
    }

    private void OnMonthEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        // Как только пользователь ввел две цифры (например, "12"), 
        // переводим фокус на поле ввода года
        if (!MonthEntry.IsFocused)
            return;

        if (e.NewTextValue?.Length == 2)
        {
            YearEntry.Focus();
        }
    }

    public async Task<bool> OnBackButtonPressedAsync()
    {
        // Если изменений не было — просто выходим (возвращаем false)
        if (!_viewModel.IsDirty)
            return false;

        // Если изменения есть — показываем диалог (плашку)
        var page = this.FindParent<Page>();

        if (page != null)
        {
            bool confirm = await page.DisplayAlertAsync(
                "Несохраненные данные",
                "Вы уверены, что хотите выйти без сохранения?",
                "Да, выйти",
                "Отмена");

            if (confirm)
            {
                // Пользователь нажал "Да". Разрешаем выход.
                return false;
            }
        }

        // Пользователь нажал "Отмена". Запрещаем выход (говорим MainPage, что мы всё обработали).
        return true;
    }

    public async void OnCategoryNameTapped(object sender, TappedEventArgs e)
    {
        if (sender is not Border border || border.BindingContext is not CategoryListItem item)
            return;

        var parentPage = this.FindParent<Page>();
        if (parentPage == null) return;

        var result = await parentPage.ShowPopupAsync<string>(CreateCategoryPickerPopup(_cardViewModel.MCCsNamesToIds.Keys, "Все покупки", true));

        if (result.Result is not null)
        {
            item.Name = result.Result;
            _viewModel.IsDirty = true;
        }
    }

    private async void OnBankClicked(object sender, TappedEventArgs e)
    {
        var parentPage = this.FindParent<Page>();
        if (parentPage == null) return;

        var result = await parentPage.ShowPopupAsync<string>(CreateCategoryPickerPopup(_cardViewModel.BankNameToBank.Keys, BankDefault, false));

        if (result.Result is not null)
            _viewModel.BankName = result.Result;
    }

    //private void OnDeleteCategoryClicked(object sender, EventArgs e)
    //{
    //    if (sender is ImageButton button && button.BindingContext is CategoryListItem item)
    //    {
    //        Categories.Remove(item);
    //    }
    //}

    //// --- Обработчик добавления новой категории ---
    //private void OnAddCategoryClicked(object sender, TappedEventArgs e)
    //{
    //    Categories.Add(new CategoryListItem("", string.Empty));
    //}
}