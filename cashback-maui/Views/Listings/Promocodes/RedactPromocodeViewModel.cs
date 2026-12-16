using cashback_domain.Entities;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.EntitiesFromUI;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace cashback_maui.Views.Listings.Promocodes;

public partial class RedactPromocodeViewModel : BaseRedactViewmodel
{
    private readonly PromotionViewModel _listViewModel;
    private readonly PromoCodeListItem? _originalItem;

    private const string StartShopName = RedactPromocodeView.ShopDefault;

    [ObservableProperty] private string shopName = StartShopName;
    [ObservableProperty] private string promoName = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string code = string.Empty;
    [ObservableProperty] private DateTime validUntil = DateTime.Today.AddDays(7);
    public DateTime MinValidUntil => DateTime.Today;

    public event Action<PromoCodeListItem?>? OnCloseRequested;

    public RedactPromocodeViewModel(
        PromoCodeListItem? fillData,
        PromotionViewModel listViewModel,
        INotificationManager notificationManager) : base(notificationManager)
    {
        _originalItem = fillData;
        _listViewModel = listViewModel;

        if (fillData is not null)
        {
            var entity = fillData.PromotionEntity;

            ShopName = listViewModel.GetPromoShopInfo(entity).Name;
            PromoName = entity.Name;
            Description = entity.Description ?? string.Empty;
            Code = entity.Code;
            ValidUntil = entity.ValidUntil ?? DateTime.Today.AddMonths(1);
            AreNotificationsEnabled = entity.AreNotificationsEnabled;
        }

        _isInitializing = false;
        IsDirty = false;
    }

    partial void OnShopNameChanged(string value) => IsDirty = true;
    partial void OnPromoNameChanged(string value) => IsDirty = true;
    partial void OnDescriptionChanged(string value) => IsDirty = true;
    partial void OnCodeChanged(string value) => IsDirty = true;
    partial void OnValidUntilChanged(DateTime value) => IsDirty = true;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!ValidateAllFields())
            return;

        if (!_listViewModel.NameToShop.TryGetValue(ShopName, out var shop) || shop.Id is null)
        {
            InvokeShowFillAllFieldsAlert("корректный магазин");
            return;
        }

        var saved = await _listViewModel.SavePromocodeAsync(new PromotionFromUI(
            shopID: shop.Id.Value,
            validUntil: ValidUntil,
            isUsed: _originalItem?.PromotionEntity.IsUsed ?? false,
            name: PromoName.Trim(),
            code: Code.Trim(),
            description: string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            id: _originalItem?.PromotionEntity.Id,
            notificationsEnabled: AreNotificationsEnabled));

        await _notificationManager.CancelPromotionNotifications(saved.PromotionEntity);

        if (AreNotificationsEnabled && !saved.PromotionEntity.IsUsed)
            await _notificationManager.SchedulePromotionNotifications(saved.PromotionEntity);

        IsDirty = false;
        OnCloseRequested?.Invoke(saved);
    }

    [RelayCommand]
    private void Cancel() => OnCloseRequested?.Invoke(null);

    private bool ValidateAllFields()
    {
        var res = (true, "");
        if (string.IsNullOrWhiteSpace(ShopName))
            res = (false, "магазин");
        else if (string.IsNullOrWhiteSpace(PromoName))
            res = (false, "название промокода");
        else if (string.IsNullOrWhiteSpace(Code))
            res = (false, "промокод");

        if (!res.Item1)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                InvokeShowFillAllFieldsAlert(res.Item2);
                InvokeScrollToFieldRequested(res.Item2);
            });
            return false;
        }

        return true;
    }
}