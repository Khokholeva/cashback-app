using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using cashback_domain.Entities;
using cashback_maui.Extensions;

namespace cashback_maui.Views
{
    public class DiscountCardListItem : INotifyPropertyChanged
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
        public string TextColor => BackGroundColor.ConvertColorToBWContrast();

        public DiscountCardListItem(IDiscountCardEntity cardEntity)
        {
            CardEntity = cardEntity ?? throw new ArgumentNullException(nameof(cardEntity));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}