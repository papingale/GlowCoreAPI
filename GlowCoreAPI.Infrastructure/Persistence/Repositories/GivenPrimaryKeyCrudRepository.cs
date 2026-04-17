
using GlowCoreAPI.Domain.Exceptions;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;


namespace GlowCoreAPI.Infrastructure.Persistence.Repositories
{
    public class GivenPrimaryKeyCrudRepository<TEntity, TKey, TContext>
        : ICrudRepository<TEntity, TKey>
        where TEntity : class, IDatabaseObject<TKey>
        where TContext : DbContext
    {
        private readonly TContext _context;

        public GivenPrimaryKeyCrudRepository(TContext context)
        {
            _context = context;
        }

        public virtual TEntity Create(TEntity entity)
        {
            var dbSet = _context.Set<TEntity>();
            var key = GetKeyAsObjectArray(entity.Key);

            if (dbSet.Find(key) != null)
                throw new DuplicatePrimaryKeyException(entity.Key);

            return dbSet.Add(entity).Entity;
        }

        public virtual IEnumerable<TEntity> BulkCreate(IEnumerable<TEntity> entities)
        {
            var dbSet = _context.Set<TEntity>();

            foreach (var entity in entities)
            {
                var key = GetKeyAsObjectArray(entity.Key);
                if (dbSet.Find(key) != null)
                    throw new DuplicatePrimaryKeyException(entity.Key);
            }

            dbSet.AddRange(entities);
            return entities;
        }

        public virtual IEnumerable<TEntity> BulkCreateAndUpdate(IEnumerable<TEntity> entities)
        {
            var dbSet = _context.Set<TEntity>();
            var results = new List<TEntity>();

            foreach (var entity in entities)
            {
                var key = GetKeyAsObjectArray(entity.Key);
                var existing = dbSet.Find(key);

                if (existing == null)
                {
                    results.Add(dbSet.Add(entity).Entity);
                }
                else
                {
                    _context.Entry(existing).CurrentValues.SetValues(entity);
                    _context.Entry(existing).State = EntityState.Modified;
                    results.Add(existing);
                }
            }

            return results;
        }

        public virtual TEntity Update(TEntity entity)
        {
            var key = GetKeyAsObjectArray(entity.Key);
            var existing = _context.Set<TEntity>().Find(key);

            if (existing == null)
                throw new ResourceNotFoundException(
                    typeof(TEntity).Name,
                    entity.Key?.ToString());

            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.Entry(existing).State = EntityState.Modified;

            return existing;
        }

        public virtual TEntity Delete(TKey id)   // ✅ FIXED
        {
            var key = GetKeyAsObjectArray(id);
            var entity = _context.Set<TEntity>().Find(key);

            if (entity == null)
                throw new ResourceNotFoundException(
                    typeof(TEntity).Name,
                    id?.ToString());

            _context.Set<TEntity>().Remove(entity);
            return entity;
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            return _context.Set<TEntity>();
        }

        public virtual TEntity GetById(TKey id)
        {
            var key = GetKeyAsObjectArray(id);
            var entity = _context.Set<TEntity>().Find(key);

            if (entity == null)
                throw new ResourceNotFoundException(
                    typeof(TEntity).Name,
                    id?.ToString());

            return entity;
        }

        public virtual bool ExistsById(TKey id)
        {
            var key = GetKeyAsObjectArray(id);
            return _context.Set<TEntity>().Find(key) != null;
        }

        private static object[] GetKeyAsObjectArray(TKey key)
        {
            if (key is ICompoundKey compoundKey)
                return compoundKey.AsObjectArray();

            return new object[] { key };
        }
    }
}
