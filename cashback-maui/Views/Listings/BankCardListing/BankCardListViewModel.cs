using cashback_domain.Entities;
using cashback_maui.Application_layer.Notifications;
using System.Text.RegularExpressions;
using cashback_maui.Metrics;

namespace cashback_maui.Views.Listings.BankCardListing
{
    public class BankCardListViewModel : BaseCardListViewmodel
    {
        private readonly IMetricManager<int?> _metricManager;
        private readonly INotificationManager _notificationManager;
        // Коллекция, которая привязана к UI
        public ObservableRangeCollection<BankCardListItem> BankCards { get; private set; } = [];

        // Полный список карт из БД (для фильтрации)
        private readonly Dictionary<int, BankCardListItem> _allCards = [];
        private readonly IBankCardLocalRepository _cardLocalRepo;
        private readonly IBankLocalRepository _bankLocalRepo;
        private readonly Dictionary<string, IBankEntity> _bankNameToBank = [];
        public IReadOnlyDictionary<string, IBankEntity> BankNameToBank { get => _bankNameToBank; }

        public BankCardListViewModel(
            IBankCardLocalRepository cardLocalRepo,
            IMCCLocalRepository mccLocalRepo,
            IBankLocalRepository bankLocalRepo,
            INotificationManager notificationManager,
            IMetricManager<int?> metricManager) : base(mccLocalRepo)
            
        {
            _cardLocalRepo = cardLocalRepo;
            _bankLocalRepo = bankLocalRepo;
            _notificationManager = notificationManager;
            _metricManager = metricManager;
        }

        public override async Task LoadAsync()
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

        private async Task LoadBanksAsyncUnsafe()
        {
            _bankNameToBank.Clear();
            await foreach (var entity in _bankLocalRepo.GetAllEntriesAsync())
            {
                _bankNameToBank.Add(entity.Name, entity);
            }
        }

        public override void ApplyFilter(string searchText)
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

        public async Task<BankCardListItem> SaveAsync(IBankCardEntity card) //// 0
        {
            var cardWithId = new BankCardListItem(await _cardLocalRepo.SaveAsync(card));

            cardWithId.LoadCategories(MCCsIdsToNames);

            _allCards[cardWithId.CardEntity.Id!.Value] = cardWithId;
            ApplyFilter(CurrentFilter);

            _metricManager.ReportSave(cardWithId.CardEntity);

            return cardWithId; //// 0
        }

        public async Task DeleteByIDAsync(int id)
        {
            if (_allCards.TryGetValue(id, out var item))
                await _notificationManager.CancelBankCardNotifications(item.CardEntity); //// 0

            //чтобы знать что я удаляю (кроме id) мне нужно найти в дб
            var card = await _cardLocalRepo.FindByIDAsync(id);
            _metricManager.ReportSave(card);

            await _cardLocalRepo.DeleteByIDAsync(id);
            _allCards.Remove(id);
            ApplyFilter(CurrentFilter);
        }
    }
}