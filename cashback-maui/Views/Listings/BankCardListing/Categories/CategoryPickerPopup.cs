using cashback_maui.Views;
using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views;
public partial class CategoryPickerPopup : Popup<string>
{
    public CategoryPickerPopup(
        IEnumerable<string> allCategories,
        string _default,
        bool isAddButtonVisible,
        Func<IEnumerable<string>, string, bool, CategoryPickerViewModel> createViewModel
        )
    {
        InitializeComponent();
        var viewModel = createViewModel(allCategories, _default, isAddButtonVisible);
        BindingContext = viewModel;
        viewModel.CloseModalWithResult += async word => await CloseAsync(word);
    }

    // Отмена — возвращаем null
    public async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync(null);
    }
}