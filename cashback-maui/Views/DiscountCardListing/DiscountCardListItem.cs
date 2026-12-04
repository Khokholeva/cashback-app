using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using cashback_domain.Entities;

namespace cashback_maui.Views
{
    internal class DiscountCardListItem : INotifyPropertyChanged
    {
        private IDiscountCardEntity _cardEntity;
        public IDiscountCardEntity CardEntity
        {
            get => _cardEntity;
            set
            {
                if (_cardEntity == value) return;
                _cardEntity = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(BackGroundColor));
                OnPropertyChanged(nameof(TextColor));
            }
        }

        public string BackGroundColor => CardEntity.BackGroundColor;
        public string TextColor => ConvertColorToBWContrast(BackGroundColor);

        public DiscountCardListItem(IDiscountCardEntity cardEntity)
        {
            CardEntity = cardEntity ?? throw new ArgumentNullException(nameof(cardEntity));
        }

        public string ConvertColorToBWContrast(string colorAsHex)
        {
            var actualColor = Color.FromArgb(colorAsHex);
            var yiq = (actualColor.Red * 299 + actualColor.Green * 587 + actualColor.Blue * 114) / 1000;
            return yiq >= 0.5 ? Colors.Black.ToHex() : Colors.White.ToHex();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}