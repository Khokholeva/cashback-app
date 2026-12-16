
using System.Collections.ObjectModel;

namespace cashback_maui.Views.Listings.Promocodes
{
    public class PromoCodeGroup : ObservableCollection<PromoCodeListItem>
    {
        public string Name { get; }

        public PromoCodeGroup(
            string name,
            IEnumerable<PromoCodeListItem> items)
            : base(items)
        {
            Name = name;
        }
    }
}

