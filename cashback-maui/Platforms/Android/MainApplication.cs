using Android.App;
using Android.Runtime;
using IO.Appmetrica.Analytics;

namespace cashback_maui
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }


        public override void OnCreate()
        {
            base.OnCreate();

            //пока что ключ харкодный - я попробовала в secrets, но он не грузится при фаст деплое
            var config = AppMetricaConfig.NewConfigBuilder("e7d3216c-92bd-4260-a302-efa0e30135c9").Build();
            AppMetrica.Activate(this, config);
            AppMetrica.EnableActivityAutoTracking(this);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
