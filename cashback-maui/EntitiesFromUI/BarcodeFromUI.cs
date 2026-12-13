using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities.Cards.Discount_Card;

namespace cashback_maui.EntitiesFromUI
{
    public class BarcodeFromUI : IBarcode
    {
        public BarcodeFromUI(string format, string value)
        {
            Format = format;
            Value = value;
        }

        public string Format { get; }
        public string Value { get; }
    }
}
