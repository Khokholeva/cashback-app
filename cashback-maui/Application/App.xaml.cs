using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Ninject;

namespace cashback_maui
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        // MAUI сам внедрит сюда IServiceProvider
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Достаем MainPage из контейнера. 
            // DI сам создаст его, передав в конструктор IContentManager, CashbacksView и т.д.
            var mainPage = _serviceProvider.GetRequiredService<MainPage>();

            return new Window(mainPage);
        }
    }
}