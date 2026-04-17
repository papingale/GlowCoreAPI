using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Exceptions;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;

namespace GlowCoreAPI.Application.Command
{
    public class BusinessObjectService<TBusinessObject, TDatabaseObject, TKey>
        : IEntityService<TBusinessObject, TKey>
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly ICrudRepository<TDatabaseObject, TKey> _repository;
        private readonly IAdapter<TBusinessObject, TDatabaseObject> _adapter;

        public BusinessObjectService(
            ICrudRepository<TDatabaseObject, TKey> repository,
            IAdapter<TBusinessObject, TDatabaseObject> adapter)
        {
            _repository = repository;
            _adapter = adapter;
        }

        public virtual TBusinessObject Create(TBusinessObject businessObject)
        {
            CheckForInvalidForeignKeys(businessObject);

            var entity = _adapter.Convert(businessObject);
            var created = _repository.Create(entity);

            return _adapter.Convert(created);
        }

        public virtual IEnumerable<TBusinessObject> BulkCreate(IEnumerable<TBusinessObject> businessObjects)
        {
            foreach (var obj in businessObjects)
                CheckForInvalidForeignKeys(obj);

            var entities = _adapter.Convert(businessObjects);
            var created = _repository.BulkCreate(entities);

            return _adapter.Convert(created);
        }

        public virtual IEnumerable<TBusinessObject> BulkCreateAndUpdate(IEnumerable<TBusinessObject> businessObjects)
        {
            foreach (var obj in businessObjects)
                CheckForInvalidForeignKeys(obj);

            var entities = _adapter.Convert(businessObjects);
            var result = _repository.BulkCreateAndUpdate(entities);

            return _adapter.Convert(result);
        }

        public virtual TBusinessObject CreateAndRead(TBusinessObject businessObject)
        {
            var created = Create(businessObject);
            return GetById(created.Key);
        }

        public virtual TBusinessObject Delete(TKey id)
        {
            var deleted = _repository.Delete(id);
            return _adapter.Convert(deleted);
        }

        public virtual List<TBusinessObject> BulkDelete(List<TKey> ids)
        {
            var result = new List<TBusinessObject>();

            foreach (var id in ids)
                result.Add(Delete(id));

            return result;
        }

        public virtual List<TBusinessObject> GetAll()
        {
            return _adapter.Convert(_repository.GetAll().ToList());
        }

        public virtual TBusinessObject GetById(TKey id)
        {
            return _adapter.Convert(_repository.GetById(id));
        }

        public virtual TBusinessObject Update(TKey id, TBusinessObject businessObject)
        {
            CheckForInvalidForeignKeys(businessObject);

            var entity = _adapter.Convert(businessObject);
            entity.Key = id;

            var updated = _repository.Update(entity);
            return _adapter.Convert(updated);
        }

        public virtual TBusinessObject UpdateAndRead(TKey id, TBusinessObject businessObject)
        {
            var updated = Update(id, businessObject);
            return GetById(updated.Key);
        }

        protected virtual void CheckForInvalidForeignKeys(TBusinessObject businessObject)
        {
            // override if needed
        }

        public void CheckExistance(TKey id)
        {
            GetById(id);
        }
    }
}