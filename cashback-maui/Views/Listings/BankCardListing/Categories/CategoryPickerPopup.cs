using cashback_maui.Views;
using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views;
public partial class CategoryPickerPopup : Popup<string>
{
    public CategoryPickerPopup(CategoryPickerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Отмена — возвращаем null
    public void OnCancelClicked(object sender, EventArgs e)
    {
        Close();
    }

    public async void Close()
    {
        await CloseAsync();
    }
}