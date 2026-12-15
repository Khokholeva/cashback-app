using System.Globalization;
using cashback_domain.Entities;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public class BankCardLocalRepository : SQLiteDBRepo<IBankCardEntity>, IBankCardLocalRepository
    {
        private readonly IBankLocalRepository _bankRepo;

        public BankCardLocalRepository(IBankLocalRepository bankRepo)
        {
            _bankRepo = bankRepo;
        }

        public override async Task DeleteByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM BankCards WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<IBankCardEntity> ReadFromDBAsync(SqliteDataReader reader)
        {
            var id = reader.GetInt32(0);
            var mccString = reader.IsDBNull(1) ? null : reader.GetString(1);

            var tempMccDict = new Dictionary<int, double>();
            if (!string.IsNullOrEmpty(mccString))
            {
                foreach (var v in mccString.Split(";"))
                {
                    var parts = v.Split("^");
                    if (parts.Length == 2 &&
                        int.TryParse(parts[0], out var mccId) &&
                        double.TryParse(parts[1], CultureInfo.InvariantCulture, out var cashback))
                    {
                        tempMccDict[mccId] = cashback;
                    }
                }
            }

            var bankId = reader.GetInt32(2);
            var additional = reader.IsDBNull(3) ? null : reader.GetString(3);
            var lastDigits = reader.IsDBNull(4) ? null : reader.GetString(4);
            var expires = reader.IsDBNull(5) ? null : reader.GetString(5);
            var cardLimit = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6);
            var notificationTimeString = reader.IsDBNull(7) ? null : reader.GetString(7);
            var notificationDay = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8);
            var backgroundColor = reader.GetString(9);
            var name = reader.GetString(10);

            TimeSpan? notificationTime = null;
            if (!string.IsNullOrEmpty(notificationTimeString))
            {
                // Новый формат: TimeSpan ("c") -> "14:30:00"
                if (TimeSpan.TryParse(notificationTimeString, CultureInfo.InvariantCulture, out var ts))
                {
                    notificationTime = ts;
                }
                // Фолбэк для старых записей: полный DateTime ("2025-01-30T14:30:00...")
                else if (DateTime.TryParse(notificationTimeString, CultureInfo.InvariantCulture,
                             DateTimeStyles.RoundtripKind, out var dt))
                {
                    notificationTime = dt.TimeOfDay;
                }
            }

            var bank = await _bankRepo.FindByIDAsync(bankId);

            return new BankCardEntityFromDB(
                tempMccDict,
                bank,
                additional,
                cardLimit,
                lastDigits,
                expires,
                notificationTime,
                notificationDay,
                id,
                backgroundColor,
                name);
        }

        public override async Task<IBankCardEntity> FindByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText =
                "SELECT id, mcc_categories, bank_id, additional, last_digits, expires, card_limit, " +
                "notification_date, notification_day, background_color, name " +
                "FROM BankCards WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return await ReadFromDBAsync(reader);

            throw new KeyNotFoundException($"ID {id} не нашлось в базе BankCards!");
        }

        public override async IAsyncEnumerable<IBankCardEntity> GetAllEntriesAsync()
        {
            using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText =
                "SELECT id, mcc_categories, bank_id, additional, last_digits, expires, card_limit, " +
                "notification_date, notification_day, background_color, name " +
                "FROM BankCards";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        public override async IAsyncEnumerable<IBankCardEntity> GetAllEntriesByIDsAsync(int?[] ids)
        {
            if (ids == null || ids.Length == 0)
                yield break;

            using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            var parameterNames = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                parameterNames[i] = $"$id{i}";
                cmd.Parameters.AddWithValue(parameterNames[i], ids[i] ?? (object)DBNull.Value);
            }

            cmd.CommandText =
                "SELECT id, mcc_categories, bank_id, additional, last_digits, expires, card_limit, " +
                "notification_date, notification_day, background_color, name " +
                $"FROM BankCards WHERE id IN ({string.Join(", ", parameterNames)})";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        protected override string GetTableCreationCommand()
        {
            return @"
                CREATE TABLE IF NOT EXISTS BankCards (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    mcc_categories TEXT,
                    bank_id INTEGER NOT NULL,
                    additional TEXT,
                    last_digits TEXT,
                    expires TEXT,
                    card_limit INTEGER,
                    notification_date TEXT,
                    notification_day INTEGER,
                    background_color TEXT NOT NULL,
                    name TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS ix_bankcards_bank ON BankCards (bank_id);";
        }

        public override async Task<IBankCardEntity> SaveAsync(IBankCardEntity entity)
        {
            using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            var mccString = string.Join(";",
                entity.MccIdToCashbackValue.Select(kv =>
                    $"{kv.Key}^{kv.Value.ToString(CultureInfo.InvariantCulture)}"));

            cmd.Parameters.AddWithValue("$mcc", mccString.Length > 0 ? mccString : DBNull.Value);
            cmd.Parameters.AddWithValue("$bid", entity.Bank.Id);
            cmd.Parameters.AddWithValue("$add", (object?)entity.AdditionalInfo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$not",
                (object?)entity.NotificationTime?.ToString("c", CultureInfo.InvariantCulture) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$not_day", (object?)entity.NotificationDay ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$last", (object?)entity.LastDigits ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$exp", (object?)entity.Expires ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$card_limit", (object?)entity.Limit ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$background_color", entity.BackGroundColor);
            cmd.Parameters.AddWithValue("$name", entity.Name);

            if (entity.Id is null)
            {
                cmd.CommandText =
                    "INSERT INTO BankCards " +
                    "(mcc_categories, bank_id, additional, last_digits, expires, card_limit, " +
                    "notification_date, notification_day, background_color, name) " +
                    "VALUES ($mcc, $bid, $add, $last, $exp, $card_limit, $not, $not_day, $background_color, $name) " +
                    "RETURNING id;";

                var result = await cmd.ExecuteScalarAsync();
                var newId = Convert.ToInt32(result);

                return new BankCardEntityFromDB(
                    entity.MccIdToCashbackValue,
                    entity.Bank,
                    entity.AdditionalInfo,
                    entity.Limit,
                    entity.LastDigits,
                    entity.Expires,
                    entity.NotificationTime,
                    entity.NotificationDay,
                    newId,
                    entity.BackGroundColor,
                    entity.Name);
            }
            else
            {
                cmd.CommandText =
                    "UPDATE BankCards " +
                    "SET mcc_categories = $mcc, bank_id = $bid, additional = $add, last_digits = $last, " +
                    "expires = $exp, card_limit = $card_limit, notification_date = $not, notification_day = $not_day, " +
                    "background_color = $background_color, name = $name " +
                    "WHERE id = $id";

                cmd.Parameters.AddWithValue("$id", entity.Id.Value);

                await cmd.ExecuteNonQueryAsync();

                return entity;
            }
        }

        public async IAsyncEnumerable<IBankCardEntity> GetAllWithCorrectMCCs(int[] mcc)
        {
            var hashMCC = mcc.ToHashSet();
            await foreach (var entity in GetAllEntriesAsync())
                if (entity.MccIdToCashbackValue.Any(kv => hashMCC.Contains(kv.Key)))
                    yield return entity;
        }
    }

    internal class BankCardEntityFromDB : IBankCardEntity
    {
        public BankCardEntityFromDB(
            Dictionary<int, double> cashBackCategories,
            IBankEntity bank,
            string? additionalInfo,
            int? limit,
            string? lastDigits,
            string? expires,
            TimeSpan? notificationTime,
            int? notificationDay,
            int? id,
            string backGroundColor,
            string name)
        {
            MccIdToCashbackValue = cashBackCategories;
            Bank = bank;
            AdditionalInfo = additionalInfo;
            Limit = limit;
            LastDigits = lastDigits;
            Expires = expires;
            NotificationTime = notificationTime;
            NotificationDay = notificationDay;
            Id = id;
            BackGroundColor = backGroundColor;
            Name = name;
        }

        public Dictionary<int, double> MccIdToCashbackValue { get; init; }
        public IBankEntity Bank { get; init; }
        public string? AdditionalInfo { get; set; }
        public TimeSpan? NotificationTime { get; set; }
        public int? NotificationDay { get; set; }
        public int? Id { get; init; }
        public int? Limit { get; set; }
        public string? LastDigits { get; set; }
        public string? Expires { get; set; }
        public string BackGroundColor { get; set; }
        public string Name { get; }
    }
}