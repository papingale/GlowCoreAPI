namespace GlowCoreAPI.Domain.Interfaces
{
    public interface ICrudRepository<TEntity, TKey>
    {
        // Queries
        TEntity GetById(TKey id);
        bool ExistsById(TKey id);
        IQueryable<TEntity> GetAll();

        // Commands
        TEntity Create(TEntity entity);
        IEnumerable<TEntity> BulkCreate(IEnumerable<TEntity> entities);
        IEnumerable<TEntity> BulkCreateAndUpdate(IEnumerable<TEntity> entities);
        TEntity Update(TEntity entity);

        TEntity Delete(TKey id); // ✅ FIXED
    }
}
