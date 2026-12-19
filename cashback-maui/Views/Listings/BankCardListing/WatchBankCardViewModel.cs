using System.Collections.ObjectModel;
using System.Globalization;
using cashback_maui.Views.Listings.BankCardListing.Categories;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.BankCardListing;

public partial class WatchBankCardViewModel : ObservableObject
{
    public string CardName { get; }
    public string BankName { get; }
    public string LimitText { get; }
    public string LastDigits { get; }
    public string Expires { get; }
    public string Note { get; }

    public bool HasBankName { get; }
    public bool HasLimit { get; }
    public bool HasLastDigits { get; }
    public bool HasExpires { get; }
    public bool HasNote { get; }

    public int? NotificationDay { get; }
    public TimeSpan? NotificationTime { get; }
    public bool HasNotification { get; }

    public ObservableCollection<CategoryListItem> Categories { get; } = new();

    public bool HasCategories => Categories.Count > 0;

    public WatchBankCardViewModel(BankCardListItem fillData, BankCardListViewModel listViewModel)
    {
        var entity = fillData.CardEntity;

        CardName = entity.Name;
        BankName = entity.Bank?.Name ?? string.Empty;
        LimitText = entity.Limit is int limit ? $"{limit} ₽" : string.Empty;
        LastDigits = entity.LastDigits ?? string.Empty;
        Expires = entity.Expires ?? string.Empty;
        Note = entity.AdditionalInfo ?? string.Empty;

        NotificationDay = entity.NotificationDay;
        NotificationTime = entity.NotificationTime;
        HasNotification = entity.NotificationDay is not null && entity.NotificationTime is not null;

        HasBankName = !string.IsNullOrWhiteSpace(BankName);
        HasLimit = !string.IsNullOrWhiteSpace(LimitText);
        HasLastDigits = !string.IsNullOrWhiteSpace(LastDigits);
        HasExpires = !string.IsNullOrWhiteSpace(Expires);
        HasNote = !string.IsNullOrWhiteSpace(Note);

        if (entity.MccIdToCashbackValue is not null)
        {
            foreach (var kv in entity.MccIdToCashbackValue)
            {
                if (listViewModel.MCCsIdsToNames.TryGetValue(kv.Key, out var mccName))
                {
                    Categories.Add(new CategoryListItem(
                        mccName,
                        kv.Value.ToString(CultureInfo.InvariantCulture)));
                }
            }
        }
    }
}