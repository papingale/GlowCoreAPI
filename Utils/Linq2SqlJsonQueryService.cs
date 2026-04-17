
using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery.Service;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Shared.Interfaces;


namespace GlowCoreAPI.Utils
{
    public class Linq2SqlJsonQueryService<TBusinessObject, TDatabaseObject, TContext,TKey> : IJsonQueryService<TBusinessObject, TKey>
        where TDatabaseObject : class, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext 
    {
        private readonly SqlQueryService<TBusinessObject, TDatabaseObject> sqlQueryService;
        private readonly ISqlQueryExecutor<TDatabaseObject> queryExecutor;
        private readonly IAdapter<TBusinessObject, TDatabaseObject> adapter;
        private readonly TContext db;


        public Linq2SqlJsonQueryService(SqlQueryService<TBusinessObject, 
            TDatabaseObject> sqlQueryService, 
            ISqlQueryExecutor<TDatabaseObject> queryExecutor,
             TContext db,
            IAdapter<TBusinessObject, TDatabaseObject> adapter)
        {
            this.sqlQueryService = sqlQueryService;
            this.queryExecutor = queryExecutor;
            this.db = db;
            this.adapter = adapter;
        }
        public IEnumerable<TBusinessObject> QueryAndSort(IJsonQueryDefinition queryDefinition)
        {
            IEnumerable<TDatabaseObject> databaseObjects =
            sqlQueryService.QueryAndSort(
                queryDefinition.QueryModel,
                queryExecutor,
                queryDefinition.Total,
                queryDefinition.OrderFirst,
                queryDefinition.SortModel);

            IEnumerable<TBusinessObject> businessObjects =
                adapter.Convert(databaseObjects);

            return businessObjects;
        }
    }
}