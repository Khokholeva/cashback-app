using CommunityToolkit.Mvvm.ComponentModel;
using cashback_domain.Entities;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class WatchPromocodeViewModel : ObservableObject
{
    public string Name { get; }
    public string Code { get; }
    public string ShopName { get; }
    public string? Description { get; }

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public string ExpiryText => _item.ExpiryLabel;

    public bool IsUsed { get; }
    public bool IsExpired { get; }

    public string StatusText =>
        IsUsed ? "Промокод использован" :
        IsExpired ? "Срок действия истёк" :
        string.Empty;

    public bool HasStatus => IsUsed || IsExpired;

    public string StatusColor => _item.BorderColor;

    public double ContentOpacity => _item.CardOpacity;

    public string DateColor => _item.DateColor;

    public DateTime? ValidUntil { get; }

    private readonly PromoCodeListItem _item;

    public WatchPromocodeViewModel(PromoCodeListItem item, PromotionViewModel listViewModel)
    {
        var entity = item.PromotionEntity;

        _item = item;

        Name = entity.Name;
        Code = entity.Code;
        Description = entity.Description;
        ValidUntil = entity.ValidUntil;
        IsUsed = entity.IsUsed;
        IsExpired = !entity.IsUsed
                    && entity.ValidUntil.HasValue
                    && entity.ValidUntil.Value.Date < DateTime.Today;

        ShopName = listViewModel.GetPromoShopInfo(entity).Name;
    }
}