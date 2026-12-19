
using Prometheus;

namespace cashback_infrastructure.Analytics
{
    public sealed class MetricCounters
    {
        public const string MeterName = "Cashback.Analytics";

        public static readonly Counter BankCardActions =
       Metrics.CreateCounter("cashback_bankcard_actions", "Действия с банковскими картами", 
           new CounterConfiguration
               {
                   LabelNames = new[] { "action" }
               });
        public static readonly Counter DiscountCardActions =
       Metrics.CreateCounter("cashback_discountcard_actions", "Действия с скидочными картами",
           new CounterConfiguration
           {
               LabelNames = new[] { "action" }
           });
        public static readonly Counter PromocodeActions =
       Metrics.CreateCounter("cashback_promocode_actions", "Действия с промокодами",
           new CounterConfiguration
           {
               LabelNames = new[] { "action" }
           });

        public static void ReportBankCardSave()
        {
            BankCardActions.WithLabels("save").Inc();
        }

        public static void ReportBankCardDeletion()
        {
            BankCardActions.WithLabels("delete").Inc();
        }
        public static void ReportBankCardEditCategories()
        {
            BankCardActions.WithLabels("edit").Inc();
        }
        public static void ReportDiscountCardSave()
        {
            DiscountCardActions.WithLabels("save").Inc();
        }
        public static void ReportDiscountCardDeletion()
        {
            DiscountCardActions.WithLabels("delete").Inc();
        }
        public static void ReportDiscountCardEditCategories()
        {
            DiscountCardActions.WithLabels("edit").Inc();
        }
        public static void ReportDiscountCardView()
        {
            DiscountCardActions.WithLabels("view").Inc();
        }
        public static void ReportPromocodeSave()
        {
            PromocodeActions.WithLabels("save").Inc();
        }
        public static void ReportPromocodeDeletion()
        {
            PromocodeActions.WithLabels("delete").Inc();
        }
        public static void ReportPromocodeUsage()
        {
            PromocodeActions.WithLabels("use").Inc();
        }

        public static void ReportPromocodeWatch()
        {
            PromocodeActions.WithLabels("watch").Inc();
        }

        public static void ReportBankCardWatch()
        {
            BankCardActions.WithLabels("watch").Inc();
        }
        public static void ReportDiscountCardWatch()
        {
            DiscountCardActions.WithLabels("watch").Inc();
        }
    }
}
