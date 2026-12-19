using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Plugin.LocalNotification;

namespace cashback_maui
{
    [Activity(Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize |
        ConfigChanges.Orientation | ConfigChanges.UiMode |
        ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density,
        ScreenOrientation = ScreenOrientation.Portrait)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            // плагин сам вызывает NotifyNotificationTapped в base.OnCreate,
            // но если у вас кастомный OnCreate без base — обязательно вызовите
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            LocalNotificationCenter.NotifyNotificationTapped(intent);
        }
    }
}
