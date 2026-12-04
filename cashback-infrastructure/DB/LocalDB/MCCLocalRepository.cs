using System;
using System.Collections.Generic;
using cashback_domain.Entities;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public class MCCLocalRepository : SQLiteDBRepo<IMCCEntity>, IMCCLocalRepository
    {
        public override async Task DeleteByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "DELETE FROM mcc WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        private IMCCEntity ReadFromDB(SqliteDataReader reader)
        {
            var id = reader.GetInt32(0);
            var name = reader.GetString(1);

            return new MCCEntityFromDB(name, id);
        }

        public override async Task<IMCCEntity> FindByIDAsync(int? id)
        {
            if (id is null)
                throw new ArgumentNullException($"{nameof(id)} был NULL!");

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "SELECT id, name FROM mcc WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return ReadFromDB(reader);

            throw new KeyNotFoundException($"MCC-кода {id} не нашлось в базе mcc!");
        }

        public override async IAsyncEnumerable<IMCCEntity> GetAllEntriesAsync()
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.CommandText = "SELECT id, name FROM mcc";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return ReadFromDB(reader);
        }

        public override async IAsyncEnumerable<IMCCEntity> GetAllEntriesByIDsAsync(int?[] ids)
        {
            if (ids == null || ids.Length == 0)
                yield break;

            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            // Динамически формируем параметры $id0, $id1, ... для безопасного IN (...)
            var parameterNames = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                parameterNames[i] = $"$id{i}";
                cmd.Parameters.AddWithValue(parameterNames[i], ids[i] ?? (object)DBNull.Value);
            }

            cmd.CommandText = $"SELECT id, name FROM mcc WHERE id IN ({string.Join(", ", parameterNames)})";

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                yield return ReadFromDB(reader);
        }

        protected override string GetTableCreationCommand()
        {
            return @"CREATE TABLE IF NOT EXISTS mcc (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL
            );";
        }

        public override async Task<IMCCEntity> SaveAsync(IMCCEntity entity)
        {
            await using var connection = await GetConnection();
            var cmd = connection.CreateCommand();

            cmd.Parameters.AddWithValue("$name", entity.Name);

            if (entity.Id is null)
            {
                cmd.CommandText =
                    "INSERT INTO mcc (name) " +
                    "VALUES ($name) " +
                    "RETURNING id;";

                // Выполняем и получаем сгенерированный ID
                var result = await cmd.ExecuteScalarAsync();
                var newId = Convert.ToInt32(result);

                // Возвращаем новый экземпляр с заполненным ID
                return new MCCEntityFromDB(entity.Name, newId);
            }
            else
            {
                cmd.CommandText =
                    "UPDATE mcc SET name = $name " +
                    "WHERE id = $id";

                cmd.Parameters.AddWithValue("$id", entity.Id.Value);

                await cmd.ExecuteNonQueryAsync();

                // При обновлении возвращаем исходный экземпляр
                return entity;
            }
        }
    }

    internal class MCCEntityFromDB : IMCCEntity
    {
        public MCCEntityFromDB(string name, int? id)
        {
            Name = name;
            Id = id;
        }

        public string Name { get; init; }

        public int? Id { get; init; } // Оставляем init, так как при вставке возвращаем новый объект

        //чтобы копировать в методах где просят интерфейс
        public IMCCEntity Clone()
        {
            return (IMCCEntity)this.MemberwiseClone();
        }
    }
}