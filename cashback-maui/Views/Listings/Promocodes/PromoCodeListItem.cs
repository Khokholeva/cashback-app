using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.Promocodes
{
    public partial class PromoCodeListItem : ObservableObject
    {
        [ObservableProperty]
        private IPromotionEntity promotionEntity;

        public PromoCodeListItem(IPromotionEntity promotionEntity)
        {
            PromotionEntity = promotionEntity;
        }
    }
}
