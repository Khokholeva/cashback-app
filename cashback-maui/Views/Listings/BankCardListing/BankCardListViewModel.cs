using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.Listings;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public class BankCardListViewModel
    {
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<BankCardListItem> BankCards { get; private set; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, BankCardListItem> _allCards = [];
        private readonly IBankCardLocalRepository _cardLocalRepo;
        private string CurrentFilter = string.Empty;

        public BankCardListViewModel(IBankCardLocalRepository cardLocalRepo)
        {
            _cardLocalRepo = cardLocalRepo;
            ApplyFilter(CurrentFilter);
        }

        public async Task LoadAsync()
        {
            _allCards.Clear();

            // Загружаем всё из БД
            await foreach (var entity in _cardLocalRepo.GetAllEntriesAsync())
                _allCards.Add(entity.Id.Value, new BankCardListItem(entity));

            // Сбрасываем фильтр, чтобы показать всё
            ApplyFilter(string.Empty);
        }

        public void ApplyFilter(string searchText)
        {
            // Если поиск пустой — показываем всё
            if (string.IsNullOrWhiteSpace(searchText))
            {
                BankCards.ReplaceRange(_allCards.Values);
                return;
            }

            // Фильтрация через регулярные выражения (без учета регистра)
            var regex = new Regex(searchText, RegexOptions.IgnoreCase);

            BankCards.ReplaceRange(
                _allCards.Values
                .Where(card => 
                regex.IsMatch(card.CardEntity.Name) 
                || regex.IsMatch(card.CardEntity.Bank.Name)));
        }

        public async Task SaveAsync(IBankCardEntity card)
        {
            var cardWithId = new BankCardListItem(await _cardLocalRepo.SaveAsync(card));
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
    }
}