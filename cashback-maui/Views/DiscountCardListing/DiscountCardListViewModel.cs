using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.Views.DiscountCardListing
{
    internal class DiscountCardListViewModel
    {
        public ObservableCollection<DiscountCardListItem> DiscountCards;
        public IDiscountCardLocalRepository localRepo;

        public DiscountCardListViewModel(IDiscountCardLocalRepository localRepo)
        {
            this.localRepo = localRepo;
        }

        public async void Load()
        {
            DiscountCards = new ObservableCollection<DiscountCardListItem>(await localRepo
                .GetAllEntriesAsync()
                .Select(c => new DiscountCardListItem(c)));
        }
    }
}
