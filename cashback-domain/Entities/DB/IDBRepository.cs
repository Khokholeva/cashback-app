namespace cashback_domain.Entities
{
    public interface IDBRepository<TEntity, TID>
        where TEntity : IEntity<TID>
    {
        public IAsyncEnumerable<TEntity> GetAllEntriesAsync();

        public Task<TEntity> FindByIDAsync(TID id);
        /// <summary>
        /// Сохраняет entity в БД и возвращает сохранённый экземпляр с заполненным ID,
        /// либо заменяет существующее вхождение и возвращает сохранённый экземпляр
        /// </summary>
        public Task<TEntity> SaveAsync(TEntity entity);

        public Task DeleteByIDAsync(TID id);

        public Task InitializeDBAsync(string dataSource);

        public IAsyncEnumerable<TEntity> GetAllEntriesByIDsAsync(TID[] ids);

    }
}
