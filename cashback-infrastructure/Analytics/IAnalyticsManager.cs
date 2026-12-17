namespace cashback_infrastructure.Analytics
{
    public interface IAnalyticsManager
    {
        public void ReportBankCardSave();
        public void ReportBankCardDeletion();
        public void ReportBankCardEditCategories();
        public void ReportDiscountCardSave();
        public void ReportDiscountCardDeletion();
        public void ReportDiscountCardEditCategories();

        public void ReportPromocodeSave();
        public void ReportPromocodeDeletion();
        public void ReportPromocodeUsage();

        public void ReportDiscountCardView();
    }
}
