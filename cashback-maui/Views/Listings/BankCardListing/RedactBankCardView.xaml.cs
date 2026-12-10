using cashback_maui.Extensions;
using cashback_maui.Navigation;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class RedactBankCardView : ContentView, IBackButtonInterceptor
{
    private readonly IContentManager _contentManager;
    private readonly RedactBankCardViewModel _viewModel;

    private readonly Func<BankCardListItem, CategoriesRedactBankCardView> _createCategoriesRedactView;
    private readonly Func<string, ColorPickerPopup> _colorPickerPopupFactory;

    public RedactBankCardView(
    IContentManager contentManager,
    BankCardListViewModel cardViewModel,
    BankCardListItem? fillData,
    Func<BankCardListItem?, CategoriesRedactBankCardView> createCategoriesRedactView,
    Func<string, ColorPickerPopup> colorPickerPopupFactory)
    {
        InitializeComponent();

        _colorPickerPopupFactory = colorPickerPopupFactory;
        _contentManager = contentManager;
        _viewModel = new RedactBankCardViewModel(cardViewModel, fillData);

        _createCategoriesRedactView = createCategoriesRedactView;

        // Прокидываем логику показа Попапа цвета

        // Обработка нажатия "Редактировать категории"
        _viewModel.OnEditCategoriesRequested += () =>
        {
            // Переходим на ранее созданный экран редактирования категорий
            // (Передаем туда текущую карту. Если fillData null, нужно создать пустую сущность)
            var categoriesView = createCategoriesRedactView(fillData);
            _contentManager.NavigateTo(categoriesView);
        };

        // Обработка закрытия (нажатие Отмена или Сохранить)
        _viewModel.OnCloseRequested += () =>
        {
            // Здесь должен быть метод возврата назад в вашем IContentManager
            // Например: _contentManager.NavigateBack();
            System.Diagnostics.Debug.WriteLine("Вернуться на главный экран");
        };

        BindingContext = _viewModel;
    }

    private async void OnPickColorClicked(object sender, EventArgs e)
    {
        // 1. Создаем Popup, передавая ему текущий цвет
        var popup = _colorPickerPopupFactory(_viewModel.SelectedColorHex);

        // 2. Находим родительскую страницу, чтобы вызвать ShowPopupAsync
        var parentPage = this.Parent.FindParent<Page>();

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

        // Пользователь нажал "Отмена". Запрещаем выход (говорим MainPage, что мы всё обработали).
        return true;
    }
}