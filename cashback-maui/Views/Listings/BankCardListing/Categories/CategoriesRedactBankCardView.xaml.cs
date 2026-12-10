using System.Collections.ObjectModel;
using cashback_maui.Extensions;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views.Listings.BankCardListing.Categories;

public partial class CategoriesRedactBankCardView : ContentView
{
	private readonly BankCardListViewModel CardViewModel;
    public ObservableCollection<CategoryListItem> Categories { get; }
    private readonly CategoryPickerViewModel CategoryViewModel;
    private readonly CategoryPickerPopup Popup;
    public CategoriesRedactBankCardView(BankCardListViewModel cardViewModel, BankCardListItem? item, CategoryPickerViewModel categoryViewModel, CategoryPickerPopup popup)
	{
		InitializeComponent();
		CardViewModel = cardViewModel;
		var MccIdsToNames = cardViewModel.MCCsIdsToNames;
        if (item is not null)
            Categories = new ObservableCollection<CategoryListItem>(
                item.CardEntity.MccIdToCashbackValue
                .Select(kv =>
                new CategoryListItem(MccIdsToNames[kv.Key], kv.Value.ToString())));
        else
            Categories = [];
        CategoryViewModel = categoryViewModel;
        Popup = popup;

        BindingContext = this;
    }

    public async void OnCategoryNameTapped(object sender, TappedEventArgs e)
    {
        if (sender is not Border border || border.BindingContext is not CategoryListItem item)
            return;

        var parentPage = Parent.FindParent<Page>();
        if (parentPage == null) return;

        var result = await parentPage.ShowPopupAsync<string>(Popup);

        if (result.Result is not null)
        {
            item.Name = result.Result;
        }
    }

    private void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        if (sender is ImageButton button && button.BindingContext is CategoryListItem item)
        {
            Categories.Remove(item);
        }
    }

    // --- Обработчик добавления новой категории ---
    private void OnAddCategoryClicked(object sender, TappedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("=== КНОПКА ДОБАВЛЕНИЯ НАЖАТА ===");

        try
        {
            Categories.Add(new CategoryListItem("", string.Empty));
            System.Diagnostics.Debug.WriteLine($"=== ДОБАВЛЕНО. ТЕКУЩИЙ РАЗМЕР: {Categories.Count} ===");
        }
        catch (Exception ex)
        {
            // Если CategoryListItem выдает ошибку при создании, мы ее увидим
            System.Diagnostics.Debug.WriteLine($"=== ОШИБКА: {ex.Message} ===");
        }
    }
}