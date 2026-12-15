using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using cashback_domain.Entities;
using cashback_maui.EntitiesFromUI;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings
{
    public abstract class BaseRedactCardViewmodel : BaseRedactViewmodel
    {
        public event Action<string>? ShowFillAllFieldsAlert;
        public event Action<int>? ScrollToCategoryRequested;
        public event Action<string>? ScrollToFieldRequested;
        public ObservableCollection<CategoryListItem> Categories { get; } = [];

        protected async Task<bool> CheckAndAddCategories()
        {

            // 2. Делаем локальную копию списка, чтобы безопасно читать его в цикле
            var categoriesCopy = Categories.ToList();

            for (var i = 0; i < categoriesCopy.Count; i++)
            {
                var category = categoriesCopy[i];
                if (category.IsErrorName ^ category.IsErrorValue)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ShowFillAllFieldsAlert?.Invoke(category.IsErrorName ? "имя категории" : "процент кэшбека");
                        ScrollToCategoryRequested?.Invoke(i);
                    });
                    return false;
                }

                if (category.IsErrorName && category.IsErrorValue)
                {
                    Categories.Remove(category);
                    continue;
                }

                // 4. Если категории нет в базе
                if (!MCCsNamesToIDs.ContainsKey(category.Name))
                    await SaveMCCAsync(new MCCFromUI(category.Name, null));
            }

            return true;
        }

        protected abstract Task SaveMCCAsync(IMCCEntity entity);
        protected abstract IReadOnlyDictionary<string, int> MCCsNamesToIDs {  get; }

        protected void InvokeShowFillAllFieldsAlert(string fieldName)
        {
            ShowFillAllFieldsAlert?.Invoke(fieldName);
        }

        protected void InvokeScrollToCategoryRequested(int categoryIndex)
        {
            ScrollToCategoryRequested?.Invoke(categoryIndex);
        }

        protected void InvokeScrollToFieldRequested(string fieldName)
        {
            ScrollToFieldRequested?.Invoke(fieldName);
        }
    }
}
