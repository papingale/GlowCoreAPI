using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace GlowCoreAPI.Infrastructure.Persistence.Repositories
{
    public class CrudRepository<TEntity, TKey> : ICrudRepository<TEntity, TKey>
        where TEntity : class, IDatabaseObject<TKey>
    {
        private readonly IDbContextFactory<GlowCoreAPIContext> _contextFactory;

        public CrudRepository(IDbContextFactory<GlowCoreAPIContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public virtual TEntity Create(TEntity entity)
        {
            using var context = _contextFactory.CreateDbContext();
            var entry = context.Set<TEntity>().Add(entity);
            context.SaveChanges();
            return entry.Entity;
        }

        public virtual IEnumerable<TEntity> BulkCreate(IEnumerable<TEntity> entities)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Set<TEntity>().AddRange(entities);
            context.SaveChanges();
            return entities;
        }

        public virtual IEnumerable<TEntity> BulkCreateAndUpdate(IEnumerable<TEntity> entities)
        {
            using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<TEntity>();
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
                    context.Entry(existing).CurrentValues.SetValues(entity);
                    results.Add(existing);
                }
            }

            context.SaveChanges();
            return results;
        }

        public virtual TEntity Delete(TKey id)   // ✅ FIXED
        {
            using var context = _contextFactory.CreateDbContext();
            var key = GetKeyAsObjectArray(id);

            var entity = context.Set<TEntity>().Find(key);
            if (entity == null)
                throw new InvalidOperationException(
                    $"Entity of type {typeof(TEntity).Name} with key {id} not found.");

            context.Set<TEntity>().Remove(entity);
            context.SaveChanges();
            return entity;
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            var context = _contextFactory.CreateDbContext();
            return context.Set<TEntity>();
        }

        public virtual TEntity GetById(TKey id)
        {
            using var context = _contextFactory.CreateDbContext();
            var key = GetKeyAsObjectArray(id);

            var entity = context.Set<TEntity>().Find(key);
            if (entity == null)
                throw new InvalidOperationException(
                    $"Entity of type {typeof(TEntity).Name} with key {id} not found.");

            return entity;
        }

        public virtual bool ExistsById(TKey id)
        {
            using var context = _contextFactory.CreateDbContext();
            var key = GetKeyAsObjectArray(id);
            return context.Set<TEntity>().Find(key) != null;
        }

        public virtual TEntity Update(TEntity entity)
        {
            using var context = _contextFactory.CreateDbContext();
            var key = GetKeyAsObjectArray(entity.Key);

            var existing = context.Set<TEntity>().Find(key);
            if (existing == null)
                throw new InvalidOperationException(
                    $"Entity of type {typeof(TEntity).Name} with key {entity.Key} not found.");

            context.Entry(existing).CurrentValues.SetValues(entity);
            context.SaveChanges();
            return existing;
        }

        private static object[] GetKeyAsObjectArray(TKey key)
        {
            if (key is ICompoundKey compoundKey)
                return compoundKey.AsObjectArray();

            return new object[] { key };
        }
    }
}
