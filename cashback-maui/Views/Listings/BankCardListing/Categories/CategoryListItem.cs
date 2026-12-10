using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.BankCardListing.Categories
{
    internal partial class CategoryListItem : ObservableObject
    {
        [ObservableProperty]
        private string name;

        partial void OnNameChanged(string value)
        {
            if (string.IsNullOrEmpty(value.Trim()))
                name = "Нажмите, чтобы выбрать...";
            else
                name = value.Trim();
        }

        [ObservableProperty]
        private string valueString;

        public CategoryListItem(string name, string valueString)
        {
            Name = name;
            ValueString = valueString;
        }
    }
}
