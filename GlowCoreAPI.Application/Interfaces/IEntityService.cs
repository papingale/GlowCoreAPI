namespace GlowCoreAPI.Application.Interface
{
    public interface IEntityService<TEntity, TKey>
    {
        TEntity GetById(TKey id);

        List<TEntity> GetAll();

        TEntity Create(TEntity entity);

        IEnumerable<TEntity> BulkCreate(IEnumerable<TEntity> dtos);

        IEnumerable<TEntity> BulkCreateAndUpdate(IEnumerable<TEntity> dtos);

        TEntity CreateAndRead(TEntity entity);

        TEntity Update(TKey id, TEntity entity);

        TEntity UpdateAndRead(TKey id, TEntity entity);

        TEntity Delete(TKey id);

        List<TEntity> BulkDelete(List<TKey> ids);

        void CheckExistance(TKey id);

    }
}
