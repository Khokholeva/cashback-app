#if ANDROID
using System.Text.Json;
using IO.Appmetrica.Analytics;
using cashback_infrastructure.Analytics;
using Android.Content;

//IO.AppmetricaAnalytics работает на net-android, infrastructure на net10, если менять там куча зависимостей ломается
namespace cashback_maui.Analytics
{
    public class AppMetricaManager: IAnalyticsManager
    {
        //если у аппметрики свои id то не нужно
        string userID;
        private const string UserIdKey = "app_user_id";

        public static string GetOrCreateUserId()
        {
            var existingId = Preferences.Default.Get<string?>(UserIdKey, null);
            if (!string.IsNullOrWhiteSpace(existingId))
            {
                return existingId;
            }

            var newId = Guid.NewGuid().ToString();
            Preferences.Default.Set(UserIdKey, newId);
            return newId;
        }

        public void Initialize()
        {
            userID = GetOrCreateUserId();
        }


        public void ReportWithString(string text)
        {
            var parameters = new Dictionary<string, object>
                {
                    {"user", userID}
                };
            string jsonParams = JsonSerializer.Serialize(parameters);
            AppMetrica.ReportEvent(text, jsonParams);
            AppMetrica.SendEventsBuffer();
        }
        public void ReportBankCardSave()
        {
            ReportWithString("bank card saved");

        }
        public void ReportBankCardDeletion()
        {
            ReportWithString("bank card deleted");
        }
        public void ReportBankCardEditCategories()
        {
            ReportWithString("bank card edited categories");
        }
        public void ReportDiscountCardSave()
        {
            ReportWithString("discount card saved");
        }

        public void ReportDiscountCardDeletion()
        {
            ReportWithString("discount card deleted");
        }

        public void ReportDiscountCardEditCategories()
        {
            ReportWithString("discount card edited categories");
        }

        public void ReportPromocodeSave()
        {
            ReportWithString("bpromocode saved");
        }

        public void ReportPromocodeDeletion()
        {
            ReportWithString("promocode deleted");
        }

        public void ReportPromocodeUsage()
        {
            ReportWithString("promocode used");
        }

        public void ReportDiscountCardView()
        {
            ReportWithString("discount card viewed");
        }
    }
}
#endif