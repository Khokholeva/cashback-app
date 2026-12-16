using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.EntitiesFromUI
{
    internal class PromotionFromUI : IPromotionEntity
    {
        public PromotionFromUI(int shopID, DateTime? validUntil, bool isUsed, string name, string code, string? description, int? id, bool notificationsEnabled)
        {
            ShopID = shopID;
            ValidUntil = validUntil;
            IsUsed = isUsed;
            Name = name;
            Code = code;
            Description = description;
            Id = id;
            AreNotificationsEnabled = notificationsEnabled;
        }

        public int ShopID { get; }

        public DateTime? ValidUntil { get; }

        public bool IsUsed { get; }

        public string Name { get; }

        public string Code { get; }

        public string? Description { get; }

        public int? Id { get; }

        public bool AreNotificationsEnabled { get; }
    }
}
