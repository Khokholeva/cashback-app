using cashback_domain.Entities;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public class BankCardListItem : INotifyPropertyChanged
    {

        public string BackGroundColor => CardEntity.BackGroundColor;

        private IBankCardEntity _cardEntity;
        public IBankCardEntity CardEntity
        {
            get => _cardEntity;
            set
            {
                if (_cardEntity == value) return;
                _cardEntity = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(BackGroundColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(AdditionalInfoString));
            }
        }

        public string TextColor => ConvertColorToBWContrast(BackGroundColor);

        public string AdditionalInfoString => GetAdditionalString();

        private string _categoriesString = string.Empty;

        public string CategoriesString
        {
            get => _categoriesString;
            private set
            {
                if (_categoriesString == value) return;
                _categoriesString = value;
                OnPropertyChanged();
            }
        }

        public BankCardListItem(IBankCardEntity cardEntity)
        {
            CardEntity = cardEntity ?? throw new ArgumentNullException(nameof(cardEntity));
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

        private string GetAdditionalString()
        {
            var stringList = new List<string>();

            if (CardEntity.Limit is not null)
                stringList.Append(CardEntity.Limit.ToString() + " ₽");
            if (CardEntity.LastDigits is not null)
                stringList.Append(CardEntity.LastDigits);
            if (CardEntity.Expires is not null)
                stringList.Append(CardEntity.Expires);

            return string.Join(" • ", stringList);
        }

        public void LoadCategories(IReadOnlyDictionary<int, string> MCCsIdToMCCs)
        {
            if (CardEntity.MccIdToCashbackValue.Count == 0)
                CategoriesString = "Пока ничего нет. Добавьте категорий!";

            else
            {
                CategoriesString = string.Join(" • ", CardEntity.MccIdToCashbackValue.Select(kvPair => $"{kvPair.Value}% {MCCsIdToMCCs[kvPair.Key]}"));
            }
        }
    }
}

