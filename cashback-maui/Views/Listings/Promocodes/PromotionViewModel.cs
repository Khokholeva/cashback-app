using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_infrastructure.Analytics;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.EntitiesFromUI;


namespace cashback_maui.Views.Listings.Promocodes
{
    public class PromotionViewModel : BaseViewModel
    {
        public ObservableCollection<PromoCodeGroup> PromoCodeGroups { get; } = [];

        private readonly IPromotionLocalRepository _promotionLocalRepository;
        private readonly Dictionary<int, PromoCodeListItem> _allPromocodes = [];
        public IReadOnlyDictionary<int, PromoCodeListItem> AllPromocodes => _allPromocodes;
        private readonly INotificationManager _notificationManager;
        private readonly IShopLocalRepository _shopLocalRepo;

        private readonly Dictionary<int, IShopEntity> idToShop = [];
        private readonly Dictionary<string, IShopEntity> nameToShop = [];

        public IReadOnlyDictionary<string, IShopEntity> NameToShop => nameToShop;

        public PromotionViewModel(
            IPromotionLocalRepository promotionLocalRepository,
            INotificationManager notificationManager,
            IShopLocalRepository shopLocalRepo)
        {
            _promotionLocalRepository = promotionLocalRepository;
            _notificationManager = notificationManager;
            _shopLocalRepo = shopLocalRepo;
        }

        public override async Task LoadAsync()
        {
            await ExecuteSafelyAsync(LoadShopsAsyncUnsafe, "Ошибка при загрузке магазинов");
            await ExecuteSafelyAsync(LoadPromocodesAsyncUnsafe, "Ошибка при загрузке промокодов");

            ApplyFilter(CurrentFilter);
        }

        private async Task LoadPromocodesAsyncUnsafe()
        {
            _allPromocodes.Clear();

            await foreach (var entity in _promotionLocalRepository.GetAllEntriesAsync())
            {
                _allPromocodes.Add(
                    entity.Id!.Value,
                    new PromoCodeListItem(entity));
            }
        }

        private async Task LoadShopsAsyncUnsafe()
        {
            idToShop.Clear();
            nameToShop.Clear();

            await foreach (var entity in _shopLocalRepo.GetAllEntriesAsync())
            {
                idToShop.Add(entity.Id!.Value, entity);
                nameToShop.Add(entity.Name, entity);
            }
        }

        public override void ApplyFilter(string filter)
        {
            CurrentFilter = filter;

            IEnumerable<PromoCodeListItem> filtered = _allPromocodes.Values;

            if (!string.IsNullOrWhiteSpace(filter))
            {
                try
                {
                    var regex = new Regex(filter, RegexOptions.IgnoreCase);

                    filtered = filtered.Where(promo =>
                        regex.IsMatch(promo.PromotionEntity.Name) ||
                        (idToShop.TryGetValue(
                            promo.PromotionEntity.ShopID,
                            out var shop) &&
                         regex.IsMatch(shop.Name)));
                }
                catch (ArgumentException)
                {
                    // Некорректное регулярное выражение — не применяем фильтр.
                }
            }

            var items = filtered.ToList();

            var active = items
                .Where(p => !p.IsUsed && !p.IsExpired)
                .ToList();

            var used = items
                .Where(p => p.IsUsed)
                .ToList();

            var expired = items
                .Where(p => p.IsExpired)
                .ToList();

            PromoCodeGroups.Clear();

            if (active.Count > 0)
                PromoCodeGroups.Add(new PromoCodeGroup("Активные", active));

            if (used.Count > 0)
                PromoCodeGroups.Add(new PromoCodeGroup("Использованные", used));

            if (expired.Count > 0)
                PromoCodeGroups.Add(new PromoCodeGroup("Истекшие", expired));
        }

        public async Task<PromoCodeListItem> SavePromocodeAsync(IPromotionEntity entity)
        {
            var promoWithID = new PromoCodeListItem(
                await _promotionLocalRepository.SaveAsync(entity));

            _allPromocodes[promoWithID.PromotionEntity.Id!.Value] = promoWithID;

            ApplyFilter(CurrentFilter);

            MetricCounters.ReportPromocodeSave();

            return promoWithID;
        }

        public async Task<PromoCodeListItem> ChangePromocodeIsUsed(
            PromoCodeListItem listItem)
        {
            var entity = listItem.PromotionEntity;

            var updatedEntity = new PromotionFromUI(
                entity.ShopID,
                entity.ValidUntil,
                !entity.IsUsed,
                entity.Name,
                entity.Code,
                entity.Description,
                entity.Id,
                entity.AreNotificationsEnabled
            );

            // Сохраняем новое состояние промокода.
            var savedEntity = await _promotionLocalRepository.SaveAsync(updatedEntity);

            var promoWithID = new PromoCodeListItem(savedEntity);

            // Отменяем уведомления, запланированные для прежнего состояния.
            await _notificationManager.CancelPromotionNotifications(entity);

            // Если промокод снова активен, планируем уведомления заново.
            if (!promoWithID.PromotionEntity.IsUsed &&
                promoWithID.PromotionEntity.AreNotificationsEnabled)
            {
                await _notificationManager.SchedulePromotionNotifications(
                    promoWithID.PromotionEntity);
            }

            _allPromocodes[promoWithID.PromotionEntity.Id!.Value] = promoWithID;

            ApplyFilter(CurrentFilter);

            MetricCounters.ReportPromocodeUsage();

            return promoWithID;
        }

        public async Task DeleteByIDAsync(int id)
        {
            if (_allPromocodes.TryGetValue(id, out var item))
            {
                await _notificationManager.CancelPromotionNotifications(
                    item.PromotionEntity);
            }

            MetricCounters.ReportPromocodeDeletion();

            await _promotionLocalRepository.DeleteByIDAsync(id);

            _allPromocodes.Remove(id);

            ApplyFilter(CurrentFilter);
        }

        public IShopEntity GetPromoShopInfo(IPromotionEntity promo)
        {
            return idToShop[promo.ShopID];
        }
    }
}
