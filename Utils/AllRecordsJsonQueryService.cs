
using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery.Service;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Shared.Interfaces;
namespace GlowCoreAPI.Utils
{
    public class AllRecordsJsonQueryService<TBusinessObject, TDatabaseObject, TContext,TKey> : IJsonQueryService<TBusinessObject,TKey>
        where TDatabaseObject : class, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext  //, IDbContext
    {
        private readonly QueryService<TBusinessObject> queryService;
        //private readonly IDbContextScopeFactory dbContextScopeFactory;
        private readonly TContext db;
        private readonly IAdapter<TBusinessObject, TDatabaseObject> adapter;

        public AllRecordsJsonQueryService(QueryService<TBusinessObject> queryService,
            //IDbContextScopeFactory dbContextScopeFactory,
            TContext db,
            IAdapter<TBusinessObject, TDatabaseObject> adapter)
        {
            this.queryService = queryService;
            //this.dbContextScopeFactory = dbContextScopeFactory;
            this.db = db;
            this.adapter = adapter;
        }

        public IEnumerable<TBusinessObject> QueryAndSort(IJsonQueryDefinition queryDefinition)
        {
            //using (IDbContextReadOnlyScope dbContextScope = dbContextScopeFactory.CreateReadOnly())
            //{
            //    TContext context = dbContextScope.DbContexts.Get<TContext>();
            //    IEnumerable<TDatabaseObject> databaseObjects = context.Set<TDatabaseObject>();
            //    IEnumerable<TBusinessObject> data = adapter.Convert(databaseObjects);
            //    return queryService.QueryAndSort(data.AsQueryable(), queryDefinition.QueryModel, queryDefinition.SortModel).ToList();
            //}

            IEnumerable<TDatabaseObject> databaseObjects = db.Set<TDatabaseObject>();
                IEnumerable<TBusinessObject> data = adapter.Convert(databaseObjects);
                return queryService.QueryAndSort(data.AsQueryable(), queryDefinition.QueryModel, queryDefinition.SortModel).ToList();
        }
    }
}