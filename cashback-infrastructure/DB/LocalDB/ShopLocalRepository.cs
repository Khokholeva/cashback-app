using cashback_domain.Entities;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public class ShopLocalRepository : SQLiteDBRepo<IShopEntity>, IShopLocalRepository
    {
        private readonly IDiscountCardLocalRepository _discountCardRepository;
        private readonly IMCCLocalRepository _mccRepository;
        private readonly IBankCardLocalRepository _bankCardRepository;

        public ShopLocalRepository(
            IDiscountCardLocalRepository discountCardRepository,
            IMCCLocalRepository mccRepository,
            IBankCardLocalRepository bankCardRepository)
        {
            _discountCardRepository = discountCardRepository;
            _mccRepository = mccRepository;
            _bankCardRepository = bankCardRepository;
        }

        private async Task<IShopEntity> ReadFromDBAsync(SqliteDataReader reader)
        {
            var id = reader.GetInt32(0);
            var name = reader.GetString(1);

            var mainMccId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
            var mccListString = reader.IsDBNull(3) ? null : reader.GetString(3);

            // 1. Собираем все уникальные ID MCC (включая основной)
            var mccIdsSet = new HashSet<int>();
            if (mainMccId.HasValue) mccIdsSet.Add(mainMccId.Value);

            var possibleMccIds = new List<int>();
            if (!string.IsNullOrEmpty(mccListString))
            {
                foreach (var mccStr in mccListString.Split(';'))
                {
                    if (int.TryParse(mccStr, out var mccId))
                    {
                        possibleMccIds.Add(mccId);
                        mccIdsSet.Add(mccId);
                    }
                }
            }

            // 2. Одним запросом достаем все нужные MCC
            var mccDict = new Dictionary<int, IMCCEntity>();
            if (mccIdsSet.Count > 0)
            {
                var idsArray = mccIdsSet.Select(i => (int?)i).ToArray();

                // Используем await foreach, чтобы не требовать пакет System.Linq.Async
                await foreach (var mcc in _mccRepository.GetAllEntriesByIDsAsync(idsArray))
                {
                    if (mcc.Id.HasValue)
                    {
                        var mccCopy = mcc.Clone();
                        mccDict[mcc.Id.Value] = mccCopy;
                    }
                }
            }

            // 3. Формируем MainMCC и PossibleMCCs на основе полученного словаря
            IMCCEntity? mainMcc = mainMccId.HasValue && mccDict.TryGetValue(mainMccId.Value, out var main)
                ? main
                : null;

            var possibleMccs = possibleMccIds
                .Where(mccId => mccDict.ContainsKey(mccId))
                .Select(mccId => mccDict[mccId])
                .ToList();

            // 4. Получаем связанные скидочные карты и банковские карты
            // (Здесь остаются запросы к БД. Если магазинов много, это всё ещё может быть N+1, 
            // но для одной сущности это нормально).
            var discountCards = await _discountCardRepository
                .GetAllShopCards(id)
                .ToArrayAsync();

            var mccIdsForBankCards = possibleMccs
                .Select(mcc => mcc.Id ?? throw new InvalidOperationException("У одного из PossibleMCCs отсутствует ID!"))
                .ToArray();

            var bankCards = await _bankCardRepository
                    .GetAllWithCorrectMCCs(mccIdsForBankCards)
                    .ToArrayAsync();

            return new ShopEntityFromDB(
                mainMcc,
                possibleMccs.ToArray(),
                name,
                discountCards,
                id,
                bankCards
            );
        }

        public override async Task DeleteByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM Shops WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        public override async Task<IShopEntity> FindByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
                SELECT id, name, main_mcc, mcc_list
                FROM Shops
                WHERE id = $id";

            cmd.Parameters.AddWithValue("$id", id.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return await ReadFromDBAsync(reader);

            throw new KeyNotFoundException($"ID {id} не нашлось в базе Shops!");
        }

        public override async IAsyncEnumerable<IShopEntity> GetAllEntriesAsync()
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
                SELECT id, name, main_mcc, mcc_list
                FROM Shops";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        public override async IAsyncEnumerable<IShopEntity> GetAllEntriesByIDsAsync(int?[] ids)
        {
            if (ids == null || ids.Length == 0)
                yield break;

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            var parameterNames = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                parameterNames[i] = $"$id{i}";
                cmd.Parameters.AddWithValue(parameterNames[i], ids[i] ?? (object)DBNull.Value);
            }

            cmd.CommandText = $@"
                SELECT id, name, main_mcc, mcc_list
                FROM Shops
                WHERE id IN ({string.Join(", ", parameterNames)})";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        protected override string GetTableCreationCommand()
        {
            return @"
                CREATE TABLE IF NOT EXISTS Shops (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL,
                    main_mcc INTEGER,
                    mcc_list TEXT
                );

                CREATE INDEX IF NOT EXISTS ix_shops_main_mcc
                ON Shops (main_mcc);";
        }

        public override async Task<IShopEntity> SaveAsync(IShopEntity entity)
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            if (entity.MainMCC is not null && entity.MainMCC.Id is null)
                throw new InvalidOperationException("У MainMCC отсутствует ID!");

            var mccIds = entity.PossibleMCCs.Select(mcc =>
                mcc.Id ?? throw new InvalidOperationException("У одного из PossibleMCCs отсутствует ID!"));

            var mccString = string.Join(";", mccIds);

            cmd.Parameters.AddWithValue("$name", entity.Name);
            cmd.Parameters.AddWithValue("$main_mcc", (object?)entity.MainMCC?.Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$mcc_list", mccString.Length > 0 ? mccString : DBNull.Value);

            if (entity.Id is null)
            {
                cmd.CommandText = @"
                    INSERT INTO Shops
                        (name, main_mcc, mcc_list)
                    VALUES
                        ($name, $main_mcc, $mcc_list)
                    RETURNING id;";

                // Выполняем и получаем сгенерированный ID
                var result = await cmd.ExecuteScalarAsync();
                var newId = Convert.ToInt32(result);

                // Возвращаем новый экземпляр с заполненным ID
                return new ShopEntityFromDB(
                    entity.MainMCC,
                    entity.PossibleMCCs,
                    entity.Name,
                    entity.DiscountCards,
                    newId,
                    entity.BankCardsWithShopMCCs);
            }
            else
            {
                cmd.CommandText = @"
                    UPDATE Shops
                    SET
                        name = $name,
                        main_mcc = $main_mcc,
                        mcc_list = $mcc_list
                    WHERE id = $id";

                cmd.Parameters.AddWithValue("$id", entity.Id.Value);

                await cmd.ExecuteNonQueryAsync();

                // При обновлении возвращаем исходный экземпляр
                return entity;
            }
        }
    }

    internal class ShopEntityFromDB : IShopEntity
    {
        public ShopEntityFromDB(
            IMCCEntity? mainMcc,
            IMCCEntity[] possibleMccs,
            string name,
            IDiscountCardEntity[] discountCards,
            int? id,
            IBankCardEntity[] bankCardsWithShopMCCs)
        {
            MainMCC = mainMcc;
            PossibleMCCs = possibleMccs;
            Name = name;
            DiscountCards = discountCards;
            Id = id;
            BankCardsWithShopMCCs = bankCardsWithShopMCCs;
        }

        public IMCCEntity? MainMCC { get; init; }

        public IMCCEntity[] PossibleMCCs { get; init; }

        public string Name { get; init; }

        public IDiscountCardEntity[] DiscountCards { get; init; }

        public int? Id { get; init; }

        public IBankCardEntity[] BankCardsWithShopMCCs { get; init; }
    }
}