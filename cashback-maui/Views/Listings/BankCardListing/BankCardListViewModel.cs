using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.Listings;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public class BankCardListViewModel : BaseViewModel
    {
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<BankCardListItem> BankCards { get; private set; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, BankCardListItem> _allCards = [];
        private readonly IBankCardLocalRepository _cardLocalRepo;
        private readonly IMCCLocalRepository _mccLocalRepo;
        private readonly IBankLocalRepository _bankLocalRepo;
        private readonly Dictionary<int, string> _mCCsIdsToNames = [];
        public IReadOnlyDictionary<int, string> MCCsIdsToNames { get => new ReadOnlyDictionary<int, string>(_mCCsIdsToNames); }

        private readonly Dictionary<string, int> _mCCsNamesToIds = [];
        public IReadOnlyDictionary<string, int> MCCsNamesToIds { get => new ReadOnlyDictionary<string, int>(_mCCsNamesToIds); }

        private readonly Dictionary<string, IBankEntity> _bankNameToBank = [];
        public IReadOnlyDictionary<string, IBankEntity> BankNameToBank { get => new ReadOnlyDictionary<string, IBankEntity>(_bankNameToBank); }
        private string CurrentFilter = string.Empty;

        public BankCardListViewModel(IBankCardLocalRepository cardLocalRepo, IMCCLocalRepository mccLocalRepo, IBankLocalRepository bankLocalRepo)
        {
            _cardLocalRepo = cardLocalRepo;
            _mccLocalRepo = mccLocalRepo;
            _bankLocalRepo = bankLocalRepo;
        }

        public async Task LoadAsync()
        {
            await ExecuteSafelyAsync(LoadCardsAsyncUnsafe, "Ошибка при загрузке карт");

            await ExecuteSafelyAsync(LoadMCCsAsyncUnsafe, "Ошибка при загрузке всех категорий");

            await ExecuteSafelyAsync(LoadBanksAsyncUnsafe, "Ошибка при загрузке банков");

            foreach (var item in _allCards.Values)
                item.LoadCategories(MCCsIdsToNames);

            ApplyFilter(CurrentFilter);
        }

        private async Task LoadCardsAsyncUnsafe()
        {
            _allCards.Clear();

            await foreach (var entity in _cardLocalRepo.GetAllEntriesAsync())
                _allCards.Add(entity.Id.Value, new BankCardListItem(entity));

        }

        private async Task LoadMCCsAsyncUnsafe()
        {
            _mCCsIdsToNames.Clear();
            _mCCsNamesToIds.Clear();

            await foreach (var entity in _mccLocalRepo.GetAllEntriesAsync())
            {
                _mCCsIdsToNames.Add(entity.Id.Value, entity.Name);
                _mCCsNamesToIds.Add(entity.Name, entity.Id.Value);
            }
        }

        private async Task LoadBanksAsyncUnsafe()
        {
            _bankNameToBank.Clear();
            await foreach (var entity in _bankLocalRepo.GetAllEntriesAsync())
            {
                _bankNameToBank.Add(entity.Name, entity);
            }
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

        public async Task SaveMCCAsync(IMCCEntity mCCEntity)
        {
            var mccWithId = await _mccLocalRepo.SaveAsync(mCCEntity);
            _mCCsIdsToNames.Add(mccWithId.Id.Value, mccWithId.Name);
            _mCCsNamesToIds.Add(mccWithId.Name, mccWithId.Id.Value);

        }
    }
}