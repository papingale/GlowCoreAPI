using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Interfaces;

namespace GlowCoreAPI.Application.Command
{
    public class EntityService<TEntity, TKey> : IEntityService<TEntity, TKey>
        where TEntity : class, IDatabaseObject<TKey>, new()
    {
        private readonly ICrudRepository<TEntity, TKey> _repository;

        public EntityService(ICrudRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public virtual TEntity Create(TEntity entity)
        {
            return _repository.Create(entity);
        }

        public virtual IEnumerable<TEntity> BulkCreate(IEnumerable<TEntity> entities)
        {
            return _repository.BulkCreate(entities);
        }

        public virtual IEnumerable<TEntity> BulkCreateAndUpdate(IEnumerable<TEntity> entities)
        {
            return _repository.BulkCreateAndUpdate(entities);
        }

        public TEntity CreateAndRead(TEntity entity)
        {
            var created = _repository.Create(entity);
            return _repository.GetById(created.Key);
        }

        public virtual TEntity Delete(TKey id)
        {
            return _repository.Delete(id);
        }

        public List<TEntity> BulkDelete(List<TKey> ids)
        {
            var deleted = new List<TEntity>();

            foreach (var id in ids)
                deleted.Add(_repository.Delete(id));

            return deleted;
        }

        public virtual List<TEntity> GetAll()
        {
            return _repository.GetAll().ToList();
        }

        public virtual TEntity GetById(TKey id)
        {
            return _repository.GetById(id);
        }

        public virtual TEntity Update(TKey id, TEntity entity)
        {
            entity.Key = id;
            return _repository.Update(entity);
        }

        public TEntity UpdateAndRead(TKey id, TEntity entity)
        {
            var updated = Update(id, entity);
            return _repository.GetById(updated.Key);
        }

        public void CheckExistance(TKey id)
        {
            _repository.GetById(id);
        }
    }
}