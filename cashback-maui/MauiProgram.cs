using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Navigation;
using cashback_maui.Views;
using cashback_maui.Views.DiscountCardListing;
using cashback_maui.Views.TopPanel;
using Microsoft.Extensions.Logging;
using ZXing.Net.Maui.Controls;

namespace cashback_maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .UseBarcodeReader();

            builder.Services.AddSingleton<IBankLocalRepository, BankLocalRepository>();
            builder.Services.AddSingleton<IBankCardLocalRepository, BankCardLocalRepository>();
            builder.Services.AddSingleton<IDiscountCardLocalRepository, DiscountCardLocalRepository>();
            builder.Services.AddSingleton<IMCCLocalRepository, MCCLocalRepository>();
            builder.Services.AddSingleton<IShopLocalRepository, ShopLocalRepository>();

            builder.Services.AddTransient<CashbacksView>();
            builder.Services.AddTransient<DiscountsView>();
            builder.Services.AddTransient<DiscountCardListViewModel>();
            builder.Services.AddTransient<MenuView>();
            builder.Services.AddTransient<TopPanelRoot>();
            builder.Services.AddTransient<RedactDiscountCardView>();

            builder.Services.AddSingleton<MainPage>();

            builder.Services.AddTransient<Func<ContentView, IContentManager>>(sp =>
                host => new ContentManager(host));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
