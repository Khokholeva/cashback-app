using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_maui.Application_layer.Notifications;

namespace cashback_maui.Views.Listings.Promocodes
{
    public class PromotionViewModel : BaseViewModel
    {

        public ObservableRangeCollection<PromoCodeListItem> Promocodes { get; } = [];
        private readonly IPromotionLocalRepository _promotionLocalRepository;
        private readonly Dictionary<int, PromoCodeListItem> _allPromocodes = [];
        private readonly INotificationManager _notificationManager;

        public PromotionViewModel(IPromotionLocalRepository promotionLocalRepository, INotificationManager notificationManager)
        {
            _promotionLocalRepository = promotionLocalRepository;
            _notificationManager = notificationManager;
        }

        public override async Task LoadAsync()
        {
            await ExecuteSafelyAsync(LoadPromocodesAsyncUnsafe, "Ошибка при загрузке промокодов");
        }

        private async Task LoadPromocodesAsyncUnsafe()
        {
            _allPromocodes.Clear();

            await foreach (var entity in _promotionLocalRepository.GetAllEntriesAsync())
                _allPromocodes.Add(entity.Id!.Value, new PromoCodeListItem(entity));
        }

        public override void ApplyFilter(string filter)
        {
            CurrentFilter = filter;

            if (string.IsNullOrWhiteSpace(CurrentFilter))
            {
                Promocodes.ReplaceRange(_allPromocodes.Values);
                return;
            }

            var regex = new Regex(filter, RegexOptions.IgnoreCase);

            Promocodes.ReplaceRange(
                _allPromocodes.Values
                .Where(promo =>
                regex.IsMatch(promo.PromotionEntity.Name)));
        }

        public async Task<PromoCodeListItem> SavePromocode(IPromotionEntity entity)
        {
            var promoWithID = new PromoCodeListItem(await _promotionLocalRepository.SaveAsync(entity));

            _allPromocodes[promoWithID.PromotionEntity.Id!.Value] = promoWithID;
            ApplyFilter(CurrentFilter);

            return promoWithID;
        }

        public async Task DeleteByIDAsync(int id)
        {
            if (_allPromocodes.TryGetValue(id, out var item))
                await _notificationManager.CancelPromotionNotifications(item.PromotionEntity); //// 0

            await _promotionLocalRepository.DeleteByIDAsync(id);
            _allPromocodes.Remove(id);
            ApplyFilter(CurrentFilter);
        }
    }
}
