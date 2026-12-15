
using cashback_infrastructure;
using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui.Extensions;
using ZXing.Net.Maui;

namespace cashback_maui.Views.Listings.DiscountCardListing;

public partial class RedactDiscountCardView : ContentView
{
    private readonly IContentManager _contentManager;
    private readonly Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> CreateWatchView;
    private readonly DiscountCardListViewModel CardViewModel;
    private readonly TopPanelCard TopPanel;
    private readonly RedactDiscountCardViewModel RedactViewModel;
    private readonly Func<IEnumerable<string>, string, bool, CategoryPickerPopup> _createPickerPopup;
    private readonly Func<string, ColorPickerPopup> _createColorPopup;

    public const string StartShopName = "Другой";

    public RedactDiscountCardView(
        TopPanelCard topPanel,
        IContentManager contentManager,
        Func<IContentManager, DiscountCardListItem, WatchDiscountCardView> createWatchView,
        DiscountCardListViewModel cardViewModel,
        DiscountCardListItem? fillData,
        Func<DiscountCardListItem?, RedactDiscountCardViewModel> createRedactViewModel,
        Func<IEnumerable<string>, string, bool, CategoryPickerPopup> createPickerPopup,
        Func<string, ColorPickerPopup> createColorPopup)
    {
        InitializeComponent();

        TopPanel = topPanel;
        _contentManager = contentManager;
        CreateWatchView = createWatchView;
        CardViewModel = cardViewModel;
        _createColorPopup = createColorPopup;
        _createPickerPopup = createPickerPopup;
        RedactViewModel = createRedactViewModel(fillData);

        TopPanel.Title = fillData is null
            ? "Добавить карту лояльности"
            : "Изменить карту лояльности";

        TopPanelHost.Content = topPanel;



        if (fillData != null)
        {
            var card = fillData.CardEntity;
            var shop = CardViewModel.GetCardShopInfo(card);

            TopPanel.DeleteAction = async () =>
            {
                await cardViewModel.DeleteByIDAsync(fillData.CardEntity.Id!.Value);
                _contentManager.GoBack();
            };
        }

        // ── ПОДПИСКА НА СОБЫТИЯ VIEWMODEL ──

        // 2. Обработка закрытия экрана (Сохранение или Отмена)
        RedactViewModel.OnCloseRequested += GoBack;

        TopPanel.BackButtonClicked += (s, e) => GoBack(null);

        // 3. Показ ошибки валидации
        RedactViewModel.ShowFillAllFieldsAlert += async fieldName =>
        {
            var page = this.Parent.FindParent<Page>();
            if (page != null)
            {
                await page.DisplayAlertAsync(
                    "Заполните все поля!",
                    $"У вас не заполнено обязательное поле: {fieldName}!",
                    "ОК"
                );
            }
        };

        // 4. Скролл к нужному полю при ошибке
        RedactViewModel.ScrollToFieldRequested += (fieldName) =>
        {
            // Прокручиваем CollectionView в начало (где находится форма)
            MainCollectionView.ScrollTo(0, position: ScrollToPosition.Start, animate: true);

            // Фокусируем поле с задержкой на анимацию
            Dispatcher.StartTimer(TimeSpan.FromMilliseconds(200), () =>
            {
                if (fieldName == "имя карты")
                {
                    CardNameEntry.Focus();
                }
                else if (fieldName == "имя магазина")
                {
                    ShopSelectorBorder.Focus(); // Убедитесь, что в XAML у Border есть x:Name="ShopSelectorBorder"
                }
                return false; // Таймер срабатывает один раз
            });
        };

        // 5. Скролл к проблемной категории
        RedactViewModel.ScrollToCategoryRequested += (index) =>
        {
            MainCollectionView.ScrollTo(index, position: ScrollToPosition.Center, animate: true);
        };

        BindingContext = RedactViewModel;
        // Тут как в первом, но ещё заполни поля данными из fillData, к базе обращайся через viewModel, там есть все необходимые методы
    }

    public async void GoBack(DiscountCardListItem? card)
    {
        if (card is not null)
        {
            _contentManager.ReplaceSub(CreateWatchView(_contentManager, card));
            return;
        }
        else if (!await OnBackButtonPressedAsync())
            _contentManager.GoBack();
    }

    public async Task<bool> OnBackButtonPressedAsync()
    {
        // Если изменений не было — просто выходим (возвращаем false)
        if (!RedactViewModel.IsDirty)
            return false;

        // Если изменения есть — показываем диалог
        var page = this.Parent.FindParent<Page>();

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

        // Пользователь нажал "Отмена". Запрещаем выход.
        return true;
    }

    private async void OnShopClicked(object sender, TappedEventArgs e)
    {
        var popup = _createPickerPopup(CardViewModel.NameToShop.Keys, StartShopName, false);

        var parentPage = this.Parent.FindParent<Page>();
        if (parentPage != null)
        {
            var result = await parentPage.ShowPopupAsync<string>(popup);
            if (result.Result != null)
            {
                RedactViewModel.ShopName = result.Result;
            }
        }
    }

    // Выбор цвета
    private async void OnPickColorClicked(object sender, EventArgs e)
    {
        var popup = _createColorPopup(RedactViewModel.SelectedColorHex);
        var parentPage = this.Parent.FindParent<Page>();
        if (parentPage != null)
        {
            var result = await parentPage.ShowPopupAsync<string>(popup);
            if (result.Result != null)
            {
                RedactViewModel.SelectedColorHex = result.Result;
            }
        }
    }

    // Сканирование камерой
    private async void OnScanBarcodeClicked(object sender, EventArgs e)
    {
        var scannerView = new BarcodeScannerView();

        // Подписываемся на результат сканирования
        scannerView.BarcodeScanned += (code, format) =>
        {
            // Закрываем сканер (если вы открывали через ContentManager)
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (_contentManager.Current is BarcodeScannerView)
                {
                    RedactViewModel.ApplyScannedBarcode(code, format);
                    _contentManager.GoBack(); // Закрываем сканер
                }
            });
        };

        // Переходим на экран сканера
        _contentManager.NavigateTo(scannerView);
    }

    // Выбор из галереи
    private async void OnPickFromGalleryClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Выбираем фото
            var photos = await MediaPicker.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });
            var photo = photos.FirstOrDefault();
            if (photo == null) return;

            var parentPage = this.FindParent<Page>();
            if (parentPage == null) return;

            // 2. Показываем попап загрузки
            var loadingPopup = new LoadingPopup();

            // ShowPopupAsync завершится, когда попап закроют (Back/тап снаружи/CloseAsync)
            Task popupTask = parentPage.ShowPopupAsync(loadingPopup);
            await Task.Delay(100); // даём попапу отрисоваться

            // 3. Запускаем декодирование и таймер
            var decodeTask = BarcodeScanner.DecodeBarcodeFromImageAsync(photo.FullPath);
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(10));

            // Если decodeTask упадёт после того, как мы перестали его ждать — не роняем приложение
            _ = decodeTask.ContinueWith(t => { _ = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);

            // 4. Ждём первое из трёх событий: результат, таймаут или закрытие попапа
            var completed = await Task.WhenAny(decodeTask, timeoutTask, popupTask);

            // Закрываем попап, если он ещё открыт
            try { await loadingPopup.CloseAsync(); } catch { }

            // 5. Таймаут
            if (completed == timeoutTask)
            {
                await parentPage.DisplayAlertAsync(
                    "Время вышло",
                    "Не удалось распознать штрих-код за отведённое время. Попробуйте ещё раз или введите номер вручную.",
                    "ОК");
                return;
            }

            // 6. Результат декодирования
            BarcodeResult? result = null;
            try
            {
                result = await decodeTask;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка декодирования: {ex.Message}");
            }

            if (result != null)
            {
                RedactViewModel.ApplyScannedBarcode(result.Value, result.Format.ToString().ToLower());
            }
            else
            {
                await parentPage.DisplayAlertAsync("Упс", "На фото не удалось распознать штрих-код", "ОК");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка галереи: {ex.Message}");
        }
    }

    public async void OnCategoryNameTapped(object sender, TappedEventArgs e)
    {
        if (sender is not Border border || border.BindingContext is not CategoryListItem item)
            return;

        var parentPage = Parent.FindParent<Page>();
        if (parentPage == null) return;

        var result = await parentPage.ShowPopupAsync<string>(_createPickerPopup(CardViewModel.MCCsNamesToIds.Keys, "Все покупки", true));

        if (result.Result is not null)
        {
            item.Name = result.Result;
            RedactViewModel.IsDirty = true;
        }
    }

    private void OnTimePickerHandlerChanged(object sender, EventArgs e)
    {
#if ANDROID
        if (sender is TimePicker timePicker && timePicker.Handler?.PlatformView is Android.Widget.EditText editText)
        {
            // Устанавливаем цвет текста напрямую
            editText.SetTextColor(Android.Graphics.Color.ParseColor("#000000"));
        }
#endif
    }
}