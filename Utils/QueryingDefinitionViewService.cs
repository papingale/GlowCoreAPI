
using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Application.Interface;

namespace GlowCoreAPI.Utils
{
    public class QueryingDefinitionViewService<TBusinessObject, TView, TContext,TKey> : IQueryingDefinitionViewService<TBusinessObject,TKey>
        where TView : class, new() where TBusinessObject : class, IBusinessObject<TKey>, new() where TContext : DbContext
    {
        protected readonly IJsonQueryService<TBusinessObject, TKey> queryService;
        //protected readonly IDbContextScopeFactory dbContextScopeFactory;
        //protected readonly TContext _dbContext;
        protected readonly IDbContextFactory<TContext> _dbContext;
        protected readonly IAdapter<TBusinessObject, TView> adapter;


        public QueryingDefinitionViewService(IDbContextFactory<TContext> dbContext,
        //  TContext dbContext,
        IAdapter<TBusinessObject, TView> adapter, IJsonQueryService<TBusinessObject, TKey> queryService)
        {
            _dbContext = dbContext;
            //this.dbContextScopeFactory = dbContextScopeFactory;
            this.adapter = adapter;
            this.queryService = queryService;
        }

        public List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            QueryDefinition.Builder builder = new QueryDefinition.Builder();
            IQueryDefinition queryDefinition = builder.SetQueryModel(queryModel)
                .SetSortModel(sortModel)
                .Build();
            return QueryAndSort(queryDefinition);
        }

        public List<TBusinessObject> QueryAndSort(IQueryDefinition queryDefinition)
        {
            IJsonQueryDefinition jsonQueryDefinition = JsonQueryDefinition.NewBuilder()
                .SetQueryModel(queryDefinition.QueryModel)
                .SetSortModel(queryDefinition.SortModel)
                .SetOrderFirst(queryDefinition.OrderFirst)
                .SetTotal(queryDefinition.Total)
                .Build();
            return queryService.QueryAndSort(jsonQueryDefinition).ToList();
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool selectDistinct)
        {
            QueryDefinition.Builder builder = new QueryDefinition.Builder();
            IQueryDefinition queryDefinition = builder.SetQueryModel(queryModel)
                .SetSortModel(sortModel)
                .SetFields(fields)
                .SetDistinct(selectDistinct)
                .Build();
            return QuerySortAndSelect(queryDefinition);
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(IQueryDefinition queryDefinition)
        {
            List<TBusinessObject> queried = QueryAndSort(queryDefinition);
            List<IDictionary<string, object>> selected = FieldSelector<TBusinessObject>.Select(queried, queryDefinition.Fields, queryDefinition.Distinct).ToList();
            return selected;
        }
    }
}