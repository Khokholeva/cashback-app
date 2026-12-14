using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.BankCardListing.Categories
{
    public partial class CategoryListItem : ObservableObject
    {
        public static string DefaultName = "Нажмите, чтобы выбрать...";
        private bool ShouldAutomaticallyPickName;

        [ObservableProperty]
        private string name;

        partial void OnNameChanged(string value)
        {
            var trimmedValue = value.Trim();
            if (string.IsNullOrEmpty(trimmedValue))
            {
                name = ShouldAutomaticallyPickName ? DefaultName : string.Empty;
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

        public CategoryListItem(string name, string valueString, bool ShouldAutomaticallyPickName = true)
        {
            Name = name;
            ValueString = valueString;
            this.ShouldAutomaticallyPickName = ShouldAutomaticallyPickName;
        }

        partial void OnValueStringChanged(string? oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(newValue))
            {
                IsErrorValue = true;
            }
            else
            {
                IsErrorValue = false;
            }

            if (!Regex.IsMatch(newValue, @"^[0-9,]+$") || !double.TryParse(newValue, out var result))
                valueString = oldValue ?? string.Empty;

            else if (result < 0)
                valueString = "0";
            else if ( result > 100)
                valueString = "100";
        }
    }
}
