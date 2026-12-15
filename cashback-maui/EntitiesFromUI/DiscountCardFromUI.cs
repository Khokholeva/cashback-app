using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;
using cashback_domain.Entities.Cards.Discount_Card;

namespace cashback_maui.EntitiesFromUI
{
    public class DiscountCardFromUI : IDiscountCardEntity
    {
        public DiscountCardFromUI(
            IBarcode? barcode, 
            int shopId, 
            string backGroundColor, 
            string name, 
            Dictionary<int, double> categoryIdToCashbackValue, 
            TimeSpan? nextNotification,
            int? id,
            int? notificationDay
            )
        {
            Barcode = barcode;
            ShopId = shopId;
            BackGroundColor = backGroundColor;
            Name = name;
            CategoryIdToCashbackValue = categoryIdToCashbackValue;
            NotificationTime = nextNotification;
            Id = id;
            NotificationDay = notificationDay;
        }

        public IBarcode? Barcode { get; }

        public int ShopId { get; }

        public string BackGroundColor { get; }

        public string Name { get; }

        public Dictionary<int, double> CategoryIdToCashbackValue { get; }

        public TimeSpan? NotificationTime { get; set; }

        public int? Id { get; }
        public int? NotificationDay { get; set; }
    }
}
