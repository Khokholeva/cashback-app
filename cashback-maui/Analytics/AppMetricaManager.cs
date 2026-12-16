#if ANDROID
using cashback_domain.Entities;
using System.Text.Json;
using IO.Appmetrica.Analytics; 

//IO.AppmetricaAnalytics работает на net-android, infrastructure на net10, если менять там куча зависимостей ломается
namespace cashback_maui.Analytics
{
    public class AppMetricaManager: IAnalyticsManager<int?>
    {

        public void ReportNamedEntityEvent(string reportString, IEntity<int?> entity)
        {
            var type = entity.GetType();
            var parameters = new Dictionary<string, object>
                {
                    { "type", type.Name},
                    { "name", type.GetProperty("Name")?.GetValue(entity) ?? "No name"}
                };
            string jsonParams = JsonSerializer.Serialize(parameters);
            AppMetrica.ReportEvent(reportString, jsonParams);
            AppMetrica.SendEventsBuffer();
        }

        public void ReportView(IEntity<int?> entity)
        {
            ReportNamedEntityEvent("entity viewed", entity);
        }

        public void ReportSave(IEntity<int?> entity)
        {
            ReportNamedEntityEvent("entity saved", entity);
        }

        public void ReportDeletion(IEntity<int?> entity)
        {
            ReportNamedEntityEvent("entity deleted", entity);
        }

        public void ReportEditCategories(IEntity<int?> entity)
        {
            ReportNamedEntityEvent("edited categories", entity);
        }

        public void ReportUsage(IPromotionEntity entity)
        {
            var parameters = new Dictionary<string, object>
                {
                    { "name", entity.Name},
                };

            string jsonParams = JsonSerializer.Serialize(parameters);
            AppMetrica.ReportEvent("promocode used", jsonParams);
        }
    }
}
#endif