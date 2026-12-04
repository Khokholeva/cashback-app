using System;
using System.Collections.Generic;
using System.Text;
using cashback_maui.Navigation;
using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views
{
    public abstract class ListingContentView : ContentView, IAppearable
    {
        public TopPanelRoot TopPanel;

        protected ListingContentView(TopPanelRoot topPanel)
        {
            TopPanel = topPanel;
            TopPanel.OnPlusButtonClicked += OnPlusButtonClicked;
            TopPanel.OnSearchTextChanged += OnSearchTextChanged;
        }

        /// <summary>
        /// Загружайте здесь данные из БД
        /// Пока идёт загрузка, должно прокручиваться колёсико
        /// </summary>
        public virtual void OnAppear() { }
        public virtual void OnDisappear() { }

        public abstract void OnPlusButtonClicked(object sender, EventArgs e);

        public abstract void OnSearchTextChanged(object sender, TextChangedEventArgs e);
    }
}
