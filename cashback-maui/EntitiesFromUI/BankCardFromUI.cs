using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.EntitiesFromUI
{
    public class BankCardFromUI : IBankCardEntity
    {
        public BankCardFromUI(
            Dictionary<int, double> mccIdToCashbackValue,
            IBankEntity bank, 
            string? additionalInfo,
            int? limit,
            string? lastDigits,
            string? expires,
            string backGroundColor,
            string name,
            DateTime? nextNotification,
            int? id,
            int? notificationDay)
        {
            MccIdToCashbackValue = mccIdToCashbackValue;
            Bank = bank;
            AdditionalInfo = additionalInfo;
            Limit = limit;
            LastDigits = lastDigits;
            Expires = expires;
            BackGroundColor = backGroundColor;
            Name = name;
            NextNotification = nextNotification;
            Id = id;
            NotificationDay = notificationDay;
        }

        public Dictionary<int, double> MccIdToCashbackValue { get; }

        public IBankEntity Bank { get; }

        public string? AdditionalInfo { get; }

        public int? Limit { get; }

        public string? LastDigits { get; }

        public string? Expires { get; }

        public string BackGroundColor { get; }

        public string Name { get; }

        public DateTime? NextNotification { get; set; }

        public int? Id { get; }
        public int? NotificationDay { get; set; }
    }
}
