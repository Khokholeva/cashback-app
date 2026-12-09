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

        [ObservableProperty]
        private string valueString;

        public CategoryListItem(string name, string valueString)
        {
            Name = name;
            ValueString = valueString;
        }
    }
}
