using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.Views.DiscountCardListing
{
    internal class DiscountCardListViewModel
    {
        public List<DiscountCardListItem> DiscountCards;
        public IDiscountCardLocalRepository localRepo;

        public DiscountCardListViewModel(IDiscountCardLocalRepository localRepo)
        {
            this.localRepo = localRepo;
        }

        public bool isReady = false;

        public async void Load()
        {
            isReady = false;
            DiscountCards = await localRepo
                .GetAllEntriesAsync()
                .Select(c => new DiscountCardListItem(c))
                .ToListAsync();
            isReady = true;
        }
    }
}
