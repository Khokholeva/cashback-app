
using System.Diagnostics.Metrics;

namespace cashback_infrastructure.Analytics
{
    public static class OPTLManager
    {
        public const string MeterName = "Cashback.Analytics";
        private static readonly Meter AppMeter = new(MeterName, "1.0.0");

        public static readonly Counter<int> BankCardActions =
       AppMeter.CreateCounter<int>("app.bankcard.actions", description: "Действия с банковскими картами");
        public static readonly Counter<int> DiscountCardActions =
       AppMeter.CreateCounter<int>("app.discountcard.actions", description: "Действия с скидочными картами");
        public static readonly Counter<int> PromocodeActions =
       AppMeter.CreateCounter<int>("app.promocode.actions", description: "Действия с промокодами");

        public static void ReportBankCardSave()
        {
            BankCardActions.Add(1, new KeyValuePair<string, object?>("type", "save"));
        }

        public static void ReportBankCardDeletion()
        {
            BankCardActions.Add(1, new KeyValuePair<string, object?>("type", "delete"));
        }
        public static void ReportBankCardEditCategories()
        {
            BankCardActions.Add(1, new KeyValuePair<string, object?>("type", "edit"));
        }
        public static void ReportDiscountCardSave()
        {
            DiscountCardActions.Add(1, new KeyValuePair<string, object?>("type", "save"));
        }
        public static void ReportDiscountCardDeletion()
        {
            DiscountCardActions.Add(1, new KeyValuePair<string, object?>("type", "delete"));
        }
        public static void ReportDiscountCardEditCategories()
        {
            DiscountCardActions.Add(1, new KeyValuePair<string, object?>("type", "edit"));
        }
        public static void ReportDiscountCardView()
        {
            DiscountCardActions.Add(1, new KeyValuePair<string, object?>("type", "view"));
        }
        public static void ReportPromocodeSave()
        {
            PromocodeActions.Add(1, new KeyValuePair<string, object?>("type", "save"));
        }
        public static void ReportPromocodeDeletion()
        {
            PromocodeActions.Add(1, new KeyValuePair<string, object?>("type", "delete"));
        }
        public static void ReportPromocodeUsage()
        {
            PromocodeActions.Add(1, new KeyValuePair<string, object?>("type", "use"));
        }
    }
}
