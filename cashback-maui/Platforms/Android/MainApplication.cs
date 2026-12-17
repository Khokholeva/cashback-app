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
            //эта часть вызывает не фатальную джава ошибку при запуске
            //в дебаг стеке видно инициализцию, подключение апи ключа, но ничего не посылается
            var config = AppMetricaConfig.NewConfigBuilder("").Build();
            AppMetrica.Activate(this, config);
            AppMetrica.EnableActivityAutoTracking(this);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
