using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Application.Command;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Application.Interface;

namespace GlowCoreAPI.Utils
{
    public class QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext> : BusinessObjectService<TBusinessObject, TDatabaseObject, TKey>,
        IQueryingDefinitionDataService<TBusinessObject, TKey> 
        where TDatabaseObject : class, IDatabaseObject<TKey>, new() 
        where TBusinessObject : class, IBusinessObject<TKey>, new() 
        where TContext : DbContext //, IDbContext
    {
        private readonly QueryingDefinitionViewService<TBusinessObject, TDatabaseObject,TContext,TKey> viewService;
        public QueryingDefinitionDataService(
             //TContext dbContext,
             IDbContextFactory<TContext> dbContext,
            ICrudRepository<TDatabaseObject, TKey> repository, 
            IAdapter<TBusinessObject, TDatabaseObject> adapter,
            IJsonQueryService<TBusinessObject,TKey> queryService)
            //: base(dbContextScopeFactory, repository, adapter)
            : base(repository, adapter)  // we will need to replace the db context in main base library as well to resolve this issue
        {
            //this.viewService = new QueryingDefinitionViewService<TBusinessObject, TDatabaseObject, TContext>(dbContextScopeFactory, adapter, queryService);
            this.viewService = new QueryingDefinitionViewService<TBusinessObject, TDatabaseObject, TContext,TKey>(dbContext, adapter, queryService);
        }

        public List<TBusinessObject> QueryAndSort(IQueryDefinition queryDefinition)
        {
            return viewService.QueryAndSort(queryDefinition);
        }

        public List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            return viewService.QueryAndSort(queryModel, sortModel);
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(IQueryDefinition queryDefinition)
        {
            return viewService.QuerySortAndSelect(queryDefinition);
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool selectDistinct)
        {
            return viewService.QuerySortAndSelect(queryModel, sortModel, fields, selectDistinct);
        }
    }
}