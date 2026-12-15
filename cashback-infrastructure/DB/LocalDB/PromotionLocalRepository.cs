
using System.Globalization;
using cashback_domain.Entities;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public class PromotionLocalRepository : SQLiteDBRepo<IPromotionEntity>, IPromotionLocalRepository
    {
        public override async Task DeleteByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM Promocodes WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        private IPromotionEntity ReadFromDB(SqliteDataReader reader)
        {
            var id = reader.GetInt32(0);

            var shopId = reader.IsDBNull(1)
                ? (int?)null
                : reader.GetInt32(1);

            var validUntilString = reader.IsDBNull(2)
                ? null
                : reader.GetString(2);

            DateTime? validUntil = null;

            if (!string.IsNullOrEmpty(validUntilString))
            {
                if (DateTime.TryParse(
                    validUntilString,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out var date))
                {
                    validUntil = date;
                }
            }

            // SQLite хранит bool как 0 или 1
            var isUsed = reader.GetInt32(3) == 1;

            var name = reader.GetString(4);
            var code = reader.GetString(5);

            var description = reader.IsDBNull(6)
                ? string.Empty
                : reader.GetString(6);

            return new PromotionEntityFromDB(
                shopId,
                validUntil,
                isUsed,
                name,
                code,
                description,
                id
            );
        }

        public override async Task<IPromotionEntity> FindByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
                SELECT id, shop_id, valid_until, is_used, name, code, description
                FROM Promocodes
                WHERE id = $id";

            cmd.Parameters.AddWithValue("$id", id.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return ReadFromDB(reader);

            throw new KeyNotFoundException(
                $"ID {id} не нашлось в базе Promocodes!");
        }

        public override async IAsyncEnumerable<IPromotionEntity> GetAllEntriesAsync()
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
                SELECT id, shop_id, valid_until, is_used, name, code, description
                FROM Promocodes";

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                yield return ReadFromDB(reader);
        }

        public override async IAsyncEnumerable<IPromotionEntity> GetAllEntriesByIDsAsync(int?[] ids)
        {
            if (ids == null || ids.Length == 0)
                yield break;

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            var parameterNames = new string[ids.Length];

            for (int i = 0; i < ids.Length; i++)
            {
                parameterNames[i] = $"$id{i}";

                cmd.Parameters.AddWithValue(
                    parameterNames[i],
                    ids[i] ?? (object)DBNull.Value);
            }

            cmd.CommandText = $@"
                SELECT id, shop_id, valid_until, is_used, name, code, description
                FROM Promocodes
                WHERE id IN ({string.Join(", ", parameterNames)})";

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                yield return ReadFromDB(reader);
        }

        protected override string GetTableCreationCommand()
        {
            return @"
                CREATE TABLE IF NOT EXISTS Promocodes (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    shop_id INTEGER,
                    valid_until TEXT,
                    is_used INTEGER NOT NULL,
                    name TEXT NOT NULL,
                    code TEXT NOT NULL,
                    description TEXT
                );

                CREATE INDEX IF NOT EXISTS ix_promocodes_shop
                ON Promocodes (shop_id);";
        }

        public override async Task<IPromotionEntity> SaveAsync(IPromotionEntity entity)
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.Parameters.AddWithValue(
                "$shop_id",
                (object?)entity.ShopID ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "$valid_until",
                (object?)entity.ValidUntil?.ToString(
                    "O",
                    CultureInfo.InvariantCulture) ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "$is_used",
                entity.IsUsed ? 1 : 0);

            cmd.Parameters.AddWithValue(
                "$name",
                entity.Name);

            cmd.Parameters.AddWithValue(
                "$code",
                entity.Code);

            cmd.Parameters.AddWithValue(
                "$description",
                (object?)entity.Description ?? DBNull.Value);

            if (entity.Id is null)
            {
                cmd.CommandText = @"
                    INSERT INTO Promocodes
                        (shop_id, valid_until, is_used, name, code, description)
                    VALUES
                        ($shop_id, $valid_until, $is_used, $name, $code, $description)
                    RETURNING id;";

                var result = await cmd.ExecuteScalarAsync();
                var newId = Convert.ToInt32(result);

                return new PromotionEntityFromDB(
                    entity.ShopID,
                    entity.ValidUntil,
                    entity.IsUsed,
                    entity.Name,
                    entity.Code,
                    entity.Description,
                    newId);
            }
            else
            {
                cmd.CommandText = @"
                    UPDATE Promocodes
                    SET
                        shop_id = $shop_id,
                        valid_until = $valid_until,
                        is_used = $is_used,
                        name = $name,
                        code = $code,
                        description = $description
                    WHERE id = $id";

                cmd.Parameters.AddWithValue("$id", entity.Id.Value);

                await cmd.ExecuteNonQueryAsync();

                return entity;
            }
        }
    }

    internal class PromotionEntityFromDB : IPromotionEntity
    {
        public PromotionEntityFromDB(
            int? shopId,
            DateTime? validUntil,
            bool isUsed,
            string name,
            string code,
            string description,
            int? id)
        {
            ShopID = shopId;
            ValidUntil = validUntil;
            IsUsed = isUsed;
            Name = name;
            Code = code;
            Description = description;
            Id = id;
        }

        public int? ShopID { get; init; }
        public DateTime? ValidUntil { get; init; }
        public bool IsUsed { get; init; }
        public string Name { get; init; }
        public string Code { get; init; }
        public string Description { get; init; }
        public int? Id { get; init; }
    }
}
