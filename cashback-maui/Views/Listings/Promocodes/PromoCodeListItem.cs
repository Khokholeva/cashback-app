using cashback_domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;

namespace cashback_maui.Views.Listings.Promocodes
{
    public partial class PromoCodeListItem : ObservableObject
    {
        [ObservableProperty]
        private IPromotionEntity promotionEntity;

        public bool IsUsed => PromotionEntity.IsUsed;

        public bool IsExpired =>
            !PromotionEntity.IsUsed &&
            PromotionEntity.ValidUntil.HasValue &&
            PromotionEntity.ValidUntil.Value.Date < DateTime.Today;

        public string ExpiryLabel =>
            PromotionEntity.ValidUntil.HasValue
                ? $"До {PromotionEntity.ValidUntil.Value:dd.MM.yy}"
                : "Без срока";

        public string BorderColor =>
            IsExpired ? "#D65B62" :
            IsUsed ? "#888888" :
            "#E8DCDC";

        public double BorderThickness =>
            IsExpired || IsUsed ? 1 : 0;

        public double CardOpacity => IsUsed ? 0.55 : 1;

        public string DateColor =>
            IsExpired ? "#D65B62" :
            IsUsed ? "#999999" :
            "#4A4444";

        public string TextColor =>
            IsUsed || IsExpired ? "#999999" : "#292929";

        public string CodeColor =>
            IsUsed || IsExpired ? "#999999" : "#111111";

        public string CheckBoxColor =>
            IsExpired ? "#D65B62" :
            IsUsed ? "#999999" :
            "#777777";


        public PromoCodeListItem(IPromotionEntity promotionEntity)
        {
            PromotionEntity = promotionEntity;
        }

        partial void OnPromotionEntityChanged(IPromotionEntity value)
        {
            OnPropertyChanged(nameof(IsUsed));
            OnPropertyChanged(nameof(IsExpired));
            OnPropertyChanged(nameof(ExpiryLabel));
            OnPropertyChanged(nameof(BorderColor));
            OnPropertyChanged(nameof(BorderThickness));
            OnPropertyChanged(nameof(CardOpacity));
            OnPropertyChanged(nameof(DateColor));
            OnPropertyChanged(nameof(TextColor));
            OnPropertyChanged(nameof(CodeColor));
            OnPropertyChanged(nameof(CheckBoxColor));
        }
    }
}
