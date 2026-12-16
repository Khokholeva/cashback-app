using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_infrastructure.DB.LocalDB;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.Metrics;
using cashback_maui.Navigation;
using cashback_maui.Views;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.Listings.DiscountCardListing;
using cashback_maui.Views.Listings.Promocodes;
using cashback_maui.Views.Loading;
using cashback_maui.Views.TopPanel;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models.AndroidOption;
using System.Globalization;
using ZXing.Net.Maui.Controls;
#if ANDROID
using IO.Appmetrica.Analytics;
#endif
namespace cashback_maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            CultureInfo.DefaultThreadCurrentUICulture =
        CultureInfo.GetCultureInfo("en-US");

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .UseBarcodeReader()
                .UseMauiCommunityToolkit()
                .UseLocalNotification(config =>
                {
                    config.AddAndroid(android =>
                    {
                        android.AddChannel(new AndroidNotificationChannelRequest
                        {
                            Id = "cashback_reminders",
                            Name = "Напоминания",
                            Description = "Напоминания о банковских и дисконтных картах, а также промокодах",
                            Importance = AndroidImportance.Default,
                            EnableVibration = true,
                            EnableSound = true
                        });
                    });
                })
                .ConfigureLifecycleEvents(events =>
                {
#if ANDROID
                    events.AddAndroid(android => android
                        .OnStop(activity =>
                        {
                            AppMetrica.SendEventsBuffer();
                        }));
#endif
                });
#if ANDROID
            var context = Android.App.Application.Context;
            var externalDir = context.GetExternalFilesDir(null)?.AbsolutePath;
            var logPath = Path.Combine(externalDir ?? FileSystem.AppDataDirectory, "app_log.txt");
            builder.Logging.AddProvider(new FileAllErrorLoggerProvider(logPath));

            builder.Services.AddSingleton<IMetricManager<int?>, AppMetricaManager>();
#endif

            builder.Services.AddSingleton<IBankLocalRepository, BankLocalRepository>();
            builder.Services.AddSingleton<IBankCardLocalRepository, BankCardLocalRepository>();
            builder.Services.AddSingleton<IDiscountCardLocalRepository, DiscountCardLocalRepository>();
            builder.Services.AddSingleton<IMCCLocalRepository, MCCLocalRepository>();
            builder.Services.AddSingleton<IShopLocalRepository, ShopLocalRepository>();
            builder.Services.AddSingleton<INotificationManager, NotificationManager>();
            builder.Services.AddSingleton<IPromotionLocalRepository, PromotionLocalRepository>();
            builder.Services.AddSingleton<ILocalMigrationManager, LocalMigrationManager>();
            builder.Services.AddTransient<TopPanelRoot>();
            builder.Services.AddTransient<TopPanelCard>();
            builder.Services.AddTransient<RedactDiscountCardView>();

            builder.Services.AddSingleton<DiscountCardListViewModel>();
            builder.Services.AddTransient<Func<IContentManager, DiscountsView>>(sp =>
                contentManager => ActivatorUtilities.CreateInstance<DiscountsView>(
                    sp,
                    contentManager
                ));
            builder.Services.AddTransient<Func<IContentManager, CashbacksView>>(sp =>
                contentManager => ActivatorUtilities.CreateInstance<CashbacksView>(
                    sp,
                    contentManager
                ));

            builder.Services.AddTransient<Func<DiscountCardListItem, WatchDiscountCardViewModel>>(sp =>
                item => ActivatorUtilities.CreateInstance<WatchDiscountCardViewModel>(
                sp, item
                ));

            builder.Services.AddTransient<Func<WatchDiscountCardViewModel, BarcodeFullscreenPopup>>(sp =>
            vm => ActivatorUtilities.CreateInstance<BarcodeFullscreenPopup>(
                sp, vm
                ));

            builder.Services.AddTransient<Func<IContentManager, DiscountCardListItem, WatchDiscountCardView>>(sp =>
                (contentManager, item) => ActivatorUtilities.CreateInstance<WatchDiscountCardView>(
                    sp,
                    contentManager,
                    item
                ));

            builder.Services.AddTransient<Func<IContentManager, DiscountCardListItem?, RedactDiscountCardView>>(sp => //не ActivatorUtilities так как в Item
                                                                                                                      //может прийти null и тогда он сломается
                (contentManager, item) => new RedactDiscountCardView(
                    sp.GetRequiredService<TopPanelCard>(),
                    contentManager,
                    sp.GetRequiredService<Func<IContentManager, DiscountCardListItem?, WatchDiscountCardView>>(),
                    sp.GetRequiredService<DiscountCardListViewModel>(),
                    item,
                    sp.GetRequiredService<Func<DiscountCardListItem?, RedactDiscountCardViewModel>>(),
                    sp.GetRequiredService<Func<IEnumerable<string>, string, bool, CategoryPickerPopup>>(),
                    sp.GetRequiredService<Func<string, ColorPickerPopup>>()
                    ));

            builder.Services.AddTransient<Func<DiscountCardListItem?, RedactDiscountCardViewModel>>(sp =>
                item => new RedactDiscountCardViewModel(
                    item,
                    sp.GetRequiredService<DiscountCardListViewModel>(),
                    sp.GetRequiredService<INotificationManager>())
            );

            builder.Services.AddTransient<Func<IContentManager, BankCardListItem?, RedactBankCardView>>(sp => //// 0
                (contentManager, item) => new RedactBankCardView(
                    sp.GetRequiredService<TopPanelCard>(),
                    contentManager,
                    sp.GetRequiredService<BankCardListViewModel>(),
                    item,
                    sp.GetRequiredService<Func<string, ColorPickerPopup>>(),
                    sp.GetRequiredService<INotificationManager>(),
                    sp.GetRequiredService<Func<IEnumerable<string>, string, bool, CategoryPickerPopup>>(),
                    sp.GetRequiredService<Func<BankCardListItem?, RedactBankCardViewModel>>()
                ));

            builder.Services.AddSingleton<BankCardListViewModel>();
            builder.Services.AddTransient<PromotionView>();

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<LoadingView>();

            builder.Services.AddSingleton<Func<Action?, Action?, TopPanelMenuPopup>>(sp =>
                (onEdit, onDelete) => new TopPanelMenuPopup(
                    onEdit,
                    onDelete
                    )
            );

            builder.Services.AddSingleton<Func<BankCardListItem?, RedactBankCardViewModel>>(sp =>
                item => new RedactBankCardViewModel(
                    sp.GetRequiredService<BankCardListViewModel>(),
                    item,
                    sp.GetRequiredService<INotificationManager>()
                    )
            );

            builder.Services.AddSingleton<Func<ContentView, IContentManager>>(sp =>
                host => new ContentManager(host));

            builder.Services.AddTransient<Func<IEnumerable<string>, string, bool, CategoryPickerPopup>>(sp =>
                (all, _default, isAddButtonVisible) => ActivatorUtilities.CreateInstance<CategoryPickerPopup>(
                    sp,
                    all,
                    _default,
                    isAddButtonVisible
                    )
                );
            builder.Services.AddTransient<Func<IEnumerable<string>, string, bool, CategoryPickerViewModel>>(sp =>
                (all, _default, isAddButtonVisible) => ActivatorUtilities.CreateInstance<CategoryPickerViewModel>(
                    sp,
                    all,
                    _default,
                    isAddButtonVisible
                    )
                );
            builder.Services.AddTransient<Func<string, ColorPickerPopup>>(sp =>
                color => ActivatorUtilities.CreateInstance<ColorPickerPopup>(
                    sp,
                    color
                ));

#if DEBUG
            builder.Logging.AddDebug();
#endif
            var buildRes = builder.Build();




            return buildRes;
        }
    }
}
