using cashback_domain.Entities;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace cashback_maui.Views.BankCardListing
{
    internal class BankCardListItem : INotifyPropertyChanged
    {
        private string _name;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string BackGroundColor => CardEntity.BackGroundColor;

        public IBankCardEntity CardEntity { get; }

        public string TextColor => ConvertColorToBWContrast(BackGroundColor);

        public BankCardListItem(IBankCardEntity cardEntity)
        {
            CardEntity = cardEntity ?? throw new ArgumentNullException(nameof(cardEntity));
            _name = cardEntity.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public string ConvertColorToBWContrast(string color)
        {
            var actualColor = Color.FromArgb(color);

            var yiq = (actualColor.Red * 299
                    + actualColor.Green * 587
                    + actualColor.Blue * 114) / 1000;

            return yiq >= 0.5
                ? Colors.Black.ToHex()
                : Colors.White.ToHex();
        }
    }
}

