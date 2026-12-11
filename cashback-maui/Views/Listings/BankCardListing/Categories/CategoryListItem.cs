using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.BankCardListing.Categories
{
    public partial class CategoryListItem : ObservableObject
    {
        public static string DefaultName = "Нажмите, чтобы выбрать...";

        [ObservableProperty]
        private string name;

        partial void OnNameChanged(string value)
        {
            var trimmedValue = value.Trim();
            if (string.IsNullOrEmpty(trimmedValue))
            {
                name = "Нажмите, чтобы выбрать...";
                IsErrorName = true;
            }
            else
            {
                name = trimmedValue;
                IsErrorName = false;
            }
        }

        [ObservableProperty]
        private bool isErrorValue;

        [ObservableProperty]
        private bool isErrorName;

        [ObservableProperty]
        private string valueString;

        public CategoryListItem(string name, string valueString)
        {
            Name = name;
            ValueString = valueString;
        }

        partial void OnValueStringChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || (double.TryParse(value, out var result) && (result > 100 || result < 0) ))
            {
                IsErrorValue = true;
            }
            else
            {
                IsErrorValue = false;
            }
        }
    }
}
