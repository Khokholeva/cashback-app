using cashback_domain.Entities;

namespace cashback_maui.Metrics
{
    public interface IMetricManager<T>
    {
        public void ReportSave(IEntity<T> entity);
        public void ReportDeletion(IEntity<T> entity);
        public void ReportEditCategories(IEntity<T> entity);
        public void ReportUsage(IPromotionEntity entity);

        public void ReportView(IEntity<T> entity);
    }
}
