using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_maui.Views.Listings;

namespace cashback_maui.Views.Listings.DiscountCardListing
{
    public class DiscountCardListViewModel : BaseViewModel
    {
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<DiscountCardListItem> DiscountCards { get; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, DiscountCardListItem> _allCards = [];
        private readonly Dictionary<int, IShopEntity> idToShop = [];

        private readonly IDiscountCardLocalRepository _cardLocalRepo;
        private readonly IShopLocalRepository _shopLocalRepo;
        private string CurrentFilter = string.Empty;

        public DiscountCardListViewModel(IDiscountCardLocalRepository cardLocalRepo, IShopLocalRepository shopLocalRepo)
        {
            _cardLocalRepo = cardLocalRepo;
            _shopLocalRepo = shopLocalRepo;
        }

        public async Task LoadAsync()
        {
            await ExecuteSafelyAsync(LoadCardsAsyncUnsafe, "Ошибка при загрузке карт");

            await ExecuteSafelyAsync(LoadShopsAsyncUnsafe, "Ошибка при загрузке магазинов");

            ApplyFilter(CurrentFilter);
        }

        public void ApplyFilter(string searchText)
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

            await foreach (var entity in _shopLocalRepo.GetAllEntriesAsync())
                idToShop.Add(entity.Id.Value, entity);
        }

        public async Task SaveAsync(IDiscountCardEntity card)
        {
            var cardWithId = new DiscountCardListItem(await _cardLocalRepo.SaveAsync(card));
            if (!_allCards.TryAdd(cardWithId.CardEntity.Id.Value, cardWithId))
                _allCards[cardWithId.CardEntity.Id.Value] = cardWithId;
            ApplyFilter(CurrentFilter);
        }

        public async Task DeleteByIDAsync(int id)
        {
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