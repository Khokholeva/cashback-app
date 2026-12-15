using System.Globalization;
using cashback_domain.Entities;
using cashback_domain.Entities.Cards.Discount_Card;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public class DiscountCardLocalRepository : SQLiteDBRepo<IDiscountCardEntity>, IDiscountCardLocalRepository
    {
        public override async Task DeleteByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM DiscountCards WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<IDiscountCardEntity> ReadFromDBAsync(SqliteDataReader reader)
        {
            var id = reader.GetInt32(0);
            var barcodeValue = reader.IsDBNull(1) ? null : reader.GetString(1);
            var barcodeTypeName = reader.IsDBNull(2) ? null : reader.GetString(2);
            var shopId = reader.GetInt32(3);
            var notificationTimeString = reader.IsDBNull(4) ? null : reader.GetString(4);
            var notificationDay = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);
            var backgroundColor = reader.GetString(6);
            var name = reader.GetString(7);
            var categoryCashbacksString = reader.IsDBNull(8) ? null : reader.GetString(8);

            var barcode = barcodeValue is null || barcodeTypeName is null
                ? null
                : new BarcodeFromDB(barcodeTypeName, barcodeValue);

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

            // Десериализация словаря категорий (аналогично BankCard)
            var categoryIdToCashbackValue = new Dictionary<int, double>();
            if (!string.IsNullOrEmpty(categoryCashbacksString))
            {
                foreach (var v in categoryCashbacksString.Split(";"))
                {
                    var parts = v.Split("^");
                    if (parts.Length == 2 &&
                        int.TryParse(parts[0], out var categoryId) &&
                        double.TryParse(parts[1], CultureInfo.InvariantCulture, out var cashback))
                    {
                        categoryIdToCashbackValue[categoryId] = cashback;
                    }
                }
            }

            return new DiscountCardEntityFromDB(
                barcode,
                shopId,
                notificationTime,
                notificationDay,
                id,
                backgroundColor,
                name,
                categoryIdToCashbackValue);
        }

        public override async Task<IDiscountCardEntity> FindByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText =
                "SELECT id, barcode_value, barcode_type, shop_id, notification_date, notification_day, " +
                "background_color, name, category_cashbacks " +
                "FROM DiscountCards WHERE id = $id";

            cmd.Parameters.AddWithValue("$id", id.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return await ReadFromDBAsync(reader);

            throw new KeyNotFoundException($"ID {id} не нашлось в базе DiscountCards!");
        }

        public override async IAsyncEnumerable<IDiscountCardEntity> GetAllEntriesAsync()
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText =
                "SELECT id, barcode_value, barcode_type, shop_id, notification_date, notification_day, " +
                "background_color, name, category_cashbacks " +
                "FROM DiscountCards";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        public override async IAsyncEnumerable<IDiscountCardEntity> GetAllEntriesByIDsAsync(int?[] ids)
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

            cmd.CommandText =
                "SELECT id, barcode_value, barcode_type, shop_id, notification_date, notification_day, " +
                "background_color, name, category_cashbacks " +
                $"FROM DiscountCards WHERE id IN ({string.Join(", ", parameterNames)})";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }

        protected override string GetTableCreationCommand()
        {
            return @"
                CREATE TABLE IF NOT EXISTS DiscountCards (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    barcode_value TEXT,
                    barcode_type TEXT,
                    shop_id INTEGER NOT NULL,
                    notification_date TEXT,
                    notification_day INTEGER,
                    background_color TEXT NOT NULL,
                    name TEXT NOT NULL,
                    category_cashbacks TEXT
                );

                CREATE INDEX IF NOT EXISTS ix_discountcards_shop ON DiscountCards (shop_id);";
        }

        public override async Task<IDiscountCardEntity> SaveAsync(IDiscountCardEntity entity)
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            var barcodeValue = entity.Barcode is null ? DBNull.Value : (object?)entity.Barcode.Value;
            var barcodeFormat = entity.Barcode is null ? DBNull.Value : (object?)entity.Barcode.Format.ToString();

            // Сериализация словаря категорий
            var categoryCashbacksString = string.Join(";",
                entity.CategoryIdToCashbackValue.Select(kv =>
                    $"{kv.Key}^{kv.Value.ToString(CultureInfo.InvariantCulture)}"));

            cmd.Parameters.AddWithValue("$barcode_value", barcodeValue);
            cmd.Parameters.AddWithValue("$barcode_type", barcodeFormat);
            cmd.Parameters.AddWithValue("$shop_id", entity.ShopId);
            cmd.Parameters.AddWithValue("$not",
                (object?)entity.NotificationTime?.ToString("c", CultureInfo.InvariantCulture) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$not_day", (object?)entity.NotificationDay ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$background_color", entity.BackGroundColor);
            cmd.Parameters.AddWithValue("$name", entity.Name);
            cmd.Parameters.AddWithValue("$cat_cashbacks",
                categoryCashbacksString.Length > 0 ? categoryCashbacksString : DBNull.Value);

            if (entity.Id is null)
            {
                cmd.CommandText =
                    "INSERT INTO DiscountCards " +
                    "(barcode_value, barcode_type, shop_id, notification_date, notification_day, " +
                    "background_color, name, category_cashbacks) " +
                    "VALUES ($barcode_value, $barcode_type, $shop_id, $not, $not_day, " +
                    "$background_color, $name, $cat_cashbacks) " +
                    "RETURNING id;";

                var result = await cmd.ExecuteScalarAsync();
                var newId = Convert.ToInt32(result);

                return new DiscountCardEntityFromDB(
                    entity.Barcode,
                    entity.ShopId,
                    entity.NotificationTime,
                    entity.NotificationDay,
                    newId,
                    entity.BackGroundColor,
                    entity.Name,
                    entity.CategoryIdToCashbackValue);
            }
            else
            {
                cmd.CommandText =
                    "UPDATE DiscountCards " +
                    "SET barcode_value = $barcode_value, barcode_type = $barcode_type, " +
                    "shop_id = $shop_id, notification_date = $not, notification_day = $not_day, " +
                    "background_color = $background_color, name = $name, category_cashbacks = $cat_cashbacks " +
                    "WHERE id = $id";

                cmd.Parameters.AddWithValue("$id", entity.Id.Value);

                await cmd.ExecuteNonQueryAsync();

                return entity;
            }
        }

        public async IAsyncEnumerable<IDiscountCardEntity> GetAllShopCards(int? shopID)
        {
            if (shopID is null)
                yield break;

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText =
                "SELECT id, barcode_value, barcode_type, shop_id, notification_date, notification_day, " +
                "background_color, name, category_cashbacks " +
                "FROM DiscountCards WHERE shop_id = $shopID";

            cmd.Parameters.AddWithValue("$shopID", shopID.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                yield return await ReadFromDBAsync(reader);
        }
    }

    internal class DiscountCardEntityFromDB : IDiscountCardEntity
    {
        public DiscountCardEntityFromDB(
            IBarcode? barcode,
            int shopId,
            TimeSpan? notificationTime,
            int? notificationDay,
            int? id,
            string backGroundColor,
            string name,
            Dictionary<int, double> categoryIdToCashbackValue)
        {
            Barcode = barcode;
            ShopId = shopId;
            NotificationTime = notificationTime;
            NotificationDay = notificationDay;
            Id = id;
            BackGroundColor = backGroundColor;
            Name = name;
            CategoryIdToCashbackValue = categoryIdToCashbackValue;
        }

        public int? Id { get; init; }
        public IBarcode? Barcode { get; set; }
        public int ShopId { get; init; }
        public TimeSpan? NotificationTime { get; set; }
        public int? NotificationDay { get; set; }
        public string BackGroundColor { get; set; }
        public string Name { get; set; }
        public Dictionary<int, double> CategoryIdToCashbackValue { get; init; }
    }

    internal class BarcodeFromDB : IBarcode
    {
        public BarcodeFromDB(string format, string value)
        {
            Format = format;
            Value = value;
        }

        public string Format { get; init; }
        public string Value { get; init; }
    }
}