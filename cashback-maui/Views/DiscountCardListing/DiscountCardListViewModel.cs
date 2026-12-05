using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;

namespace cashback_maui.Views.DiscountCardListing
{
    public class DiscountCardListViewModel
    {
        // Коллекция, которая привязана к UI
        public ObservableCollection<DiscountCardListItem> DiscountCards { get; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly List<DiscountCardListItem> _allCards = [];
        private readonly Dictionary<int, IShopEntity> idToShop = [];

        private readonly IDiscountCardLocalRepository _cardLocalRepo;
        private readonly IShopLocalRepository _shopLocalRepo;

        public DiscountCardListViewModel(ObservableCollection<DiscountCardListItem> discountCards, IDiscountCardLocalRepository cardLocalRepo, IShopLocalRepository shopLocalRepo)
        {
            DiscountCards = discountCards;
            _cardLocalRepo = cardLocalRepo;
            _shopLocalRepo = shopLocalRepo;
        }

        public async Task LoadAsync()
        {
            _allCards.Clear();

            // Загружаем всё из БД
            await foreach (var entity in _cardLocalRepo.GetAllEntriesAsync())
                _allCards.Add(new DiscountCardListItem(entity));

            await foreach (var entity in _shopLocalRepo.GetAllEntriesAsync())
                idToShop.Add(entity.Id.Value, entity);

            // Сбрасываем фильтр, чтобы показать всё
            ApplyFilter(string.Empty);
        }

        public void ApplyFilter(string searchText)
        {
            DiscountCards.Clear();

            // Если поиск пустой — показываем всё
            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var card in _allCards)
                    DiscountCards.Add(card);
                return;
            }

            // Фильтрация через регулярные выражения (без учета регистра)
            var regex = new Regex(searchText, RegexOptions.IgnoreCase);

            foreach (var card in _allCards)
            {
                // Проверяем имя карты
                bool matchesName = regex.IsMatch(card.CardEntity.Name);

                // Проверяем имя магазина (если магазин привязан)
                bool matchesShop = regex.IsMatch(idToShop[card.CardEntity.ShopId].Name);

                if (matchesName || matchesShop)
                {
                    DiscountCards.Add(card);
                }
            }
        }
    }
}