using System.Collections.ObjectModel;
using cashback_maui.Extensions;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views.Listings.BankCardListing.Categories;

public partial class CategoriesRedactBankCardView : ContentView
{
	private readonly BankCardListViewModel CardViewModel;
    private readonly BankCardListItem Item;
    private readonly ObservableCollection<CategoryListItem> Categories;
    private readonly CategoryPickerViewModel CategoryViewModel;
    private readonly CategoryPickerPopup Popup;
    public CategoriesRedactBankCardView(BankCardListViewModel cardViewModel, BankCardListItem item, CategoryPickerViewModel categoryViewModel, CategoryPickerPopup popup)
	{
		InitializeComponent();
		CardViewModel = cardViewModel;
		Item = item;
		var MccIdsToNames = cardViewModel.MCCsIdsToNames;
		Categories = new ObservableCollection<CategoryListItem>(
			Item.CardEntity.MccIdToCashbackValue
			.Select(kv => 
			new CategoryListItem(MccIdsToNames[kv.Key], kv.Value.ToString())));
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

        if (result.Result is string selectedCategory)
        {
            item.Name = selectedCategory;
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
        Categories.Add(new CategoryListItem("Нажмите, чтобы выбрать...", string.Empty));
    }
}