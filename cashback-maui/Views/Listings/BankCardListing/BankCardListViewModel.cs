using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using cashback_domain.Entities;
using cashback_infrastructure.DB;
using cashback_maui.Views.Listings.BankCardListing;
using cashback_maui.Views.Listings;
using cashback_maui.Application_layer.Notifications; //// 0

namespace cashback_maui.Views.Listings.BankCardListing
{
    public class BankCardListViewModel : BaseViewModel
    {
        private readonly INotificationManager _notificationManager; //// 0
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<BankCardListItem> BankCards { get; private set; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, BankCardListItem> _allCards = [];
        private readonly IBankCardLocalRepository _cardLocalRepo;
        private readonly IMCCLocalRepository _mccLocalRepo;
        private readonly IBankLocalRepository _bankLocalRepo;
        private readonly Dictionary<int, string> _mCCsIdsToNames = [];
        public IReadOnlyDictionary<int, string> MCCsIdsToNames { get => _mCCsIdsToNames; }

        private readonly Dictionary<string, int> _mCCsNamesToIds = new(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, int> MCCsNamesToIds { get => _mCCsNamesToIds; }

        private readonly Dictionary<string, IBankEntity> _bankNameToBank = [];
        public IReadOnlyDictionary<string, IBankEntity> BankNameToBank { get => _bankNameToBank; }
        private string CurrentFilter = string.Empty;

        public BankCardListViewModel(
            IBankCardLocalRepository cardLocalRepo, 
            IMCCLocalRepository mccLocalRepo, 
            IBankLocalRepository bankLocalRepo,
            INotificationManager notificationManager) //// 0
        {
            _cardLocalRepo = cardLocalRepo;
            _mccLocalRepo = mccLocalRepo;
            _bankLocalRepo = bankLocalRepo;
            _notificationManager = notificationManager; //// 0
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
                _mCCsIdsToNames[entity.Id.Value] = entity.Name;
                _mCCsNamesToIds[entity.Name.Trim()] = entity.Id.Value;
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
            CurrentFilter = searchText;
            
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

        public async Task<IBankCardEntity> SaveAsync(IBankCardEntity card) //// 0
        {
            var cardWithId = new BankCardListItem(await _cardLocalRepo.SaveAsync(card));

            cardWithId.LoadCategories(MCCsIdsToNames);

            if (!_allCards.TryAdd(cardWithId.CardEntity.Id.Value, cardWithId))
                _allCards[cardWithId.CardEntity.Id.Value] = cardWithId;
            ApplyFilter(CurrentFilter);

            return cardWithId.CardEntity; //// 0
        }

        public async Task DeleteByIDAsync(int id)
        {
            if (_allCards.TryGetValue(id, out var item))
                await _notificationManager.CancelBankCardNotifications(item.CardEntity); //// 0

            await _cardLocalRepo.DeleteByIDAsync(id);
            _allCards.Remove(id);
            ApplyFilter(CurrentFilter);
        }

        public async Task SaveMCCAsync(IMCCEntity mCCEntity)
        {
            var mccWithId = await _mccLocalRepo.SaveAsync(mCCEntity);

            _mCCsIdsToNames[mccWithId.Id.Value] = mccWithId.Name;
            _mCCsNamesToIds[mccWithId.Name.Trim()] = mccWithId.Id.Value;

        }
    }
}