using cashback_domain.Entities;
using cashback_maui.Application_layer.Notifications;
using cashback_maui.Metrics;
using System.Text.RegularExpressions;

namespace cashback_maui.Views.Listings.DiscountCardListing
{
    public class DiscountCardListViewModel : BaseCardListViewmodel
    {
        private readonly IMetricManager<int?> _metricManager;
        private readonly INotificationManager _notificationManager;
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<DiscountCardListItem> DiscountCards { get; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, DiscountCardListItem> _allCards = [];
        private readonly Dictionary<int, IShopEntity> idToShop = [];
        private readonly Dictionary<string, IShopEntity> nameToShop = [];
        public IReadOnlyDictionary<string, IShopEntity> NameToShop { get => nameToShop; }

        private readonly IDiscountCardLocalRepository _cardLocalRepo;
        private readonly IShopLocalRepository _shopLocalRepo;

        public DiscountCardListViewModel(
            IDiscountCardLocalRepository cardLocalRepo,
            IShopLocalRepository shopLocalRepo,
            IMCCLocalRepository mCCLocalRepository,
            INotificationManager notificationManager,
            IMetricManager<int?> metricManager) : base(mCCLocalRepository)
        {
            _cardLocalRepo = cardLocalRepo;
            _shopLocalRepo = shopLocalRepo;
            _notificationManager = notificationManager;
            _metricManager = metricManager;
        }

        public override async Task LoadAsync()
        {
            await ExecuteSafelyAsync(LoadCardsAsyncUnsafe, "Ошибка при загрузке карт");

            await ExecuteSafelyAsync(LoadShopsAsyncUnsafe, "Ошибка при загрузке магазинов");

            await ExecuteSafelyAsync(LoadMCCsAsyncUnsafe, "Ошибка при загрузке всех категорий");

            ApplyFilter(CurrentFilter);
        }

        public override void ApplyFilter(string searchText)
        {
            CurrentFilter = searchText;
            DiscountCards.Clear();

            // Если поиск пустой — показываем всё
            if (string.IsNullOrWhiteSpace(searchText))
            {
                DiscountCards.ReplaceRange(_allCards.Values);
                return;
            }

            // Фильтрация через регулярные выражения (без учета регистра)
            var regex = new Regex(searchText, RegexOptions.IgnoreCase);

            DiscountCards.ReplaceRange(
                _allCards.Values
                .Where(card =>
                regex.IsMatch(card.CardEntity.Name)
                || regex.IsMatch(idToShop[card.CardEntity.ShopId].Name)));
        }

        private async Task LoadCardsAsyncUnsafe()
        {
            _allCards.Clear();

            await foreach (var entity in _cardLocalRepo.GetAllEntriesAsync())
                _allCards.Add(entity.Id.Value, new DiscountCardListItem(entity));

        }

        private async Task LoadShopsAsyncUnsafe()
        {
            idToShop.Clear();
            nameToShop.Clear();

            await foreach (var entity in _shopLocalRepo.GetAllEntriesAsync())
            {
                idToShop.Add(entity.Id.Value, entity);
                nameToShop.Add(entity.Name, entity);
            }
        }

        public async Task<DiscountCardListItem> SaveAsync(IDiscountCardEntity card)
        {
            var cardWithId = new DiscountCardListItem(await _cardLocalRepo.SaveAsync(card));
            _allCards[cardWithId.CardEntity.Id!.Value] = cardWithId;
            ApplyFilter(CurrentFilter);
            _metricManager.ReportSave(cardWithId.CardEntity);
            return cardWithId;
        }

        public async Task DeleteByIDAsync(int id)
        {
            if (_allCards.TryGetValue(id, out var item))
                await _notificationManager.CancelDiscountCardNotifications(item.CardEntity);

            //чтобы знать что я удаляю (кроме id) мне нужно найти в дб
            var card = await _cardLocalRepo.FindByIDAsync(id);
            _metricManager.ReportSave(card);

            await _cardLocalRepo.DeleteByIDAsync(id);
            _allCards.Remove(id);
            ApplyFilter(CurrentFilter);
        }

        public IShopEntity GetCardShopInfo(IDiscountCardEntity card)
        {
            return idToShop[card.ShopId];
        }
    }
}