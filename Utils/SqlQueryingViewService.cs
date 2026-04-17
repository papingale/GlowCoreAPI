using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Application.Querying;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Service;
using GlowCoreJsonQuery.Sort;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
namespace GlowCoreAPI.Utils
{
    public class SqlQueryingViewService<TBusinessObject, TDatabaseObject,TKey> : IQueryingViewService<TBusinessObject,TKey>
        where TDatabaseObject : class, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly SqlQueryService<TBusinessObject, TDatabaseObject> sqlQueryService;
        private readonly ISqlQueryExecutor<TDatabaseObject> queryExecutor;
        private readonly IAdapter<TBusinessObject, TDatabaseObject> adapter;

        public SqlQueryingViewService(
            IAdapter<TBusinessObject, TDatabaseObject> adapter,
            SqlQueryService<TBusinessObject, TDatabaseObject> sqlQueryService,
            ISqlQueryExecutor<TDatabaseObject> executor
            )
        {
            this.adapter = adapter;
            this.sqlQueryService = sqlQueryService;
            this.queryExecutor = executor;
        }

        public List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            return QueryAndSort(queryModel, sortModel, 100, true);
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool selectDistinct)
        {
            List<TBusinessObject> queried = QueryAndSort(queryModel, sortModel, 100, true);
            List<IDictionary<string, object>> selection = FieldSelector<TBusinessObject>.Select(queried, fields, selectDistinct).ToList();
            return selection;

        }

        public List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel, int maxTotalNumberOfElements = 100, bool orderFirst = true)
        {
         


                //var f = System.Data.Common.DbProviderFactories.GetFactory("Microsoft.Data.SqlClient");
                //Console.WriteLine(f.GetType().AssemblyQualifiedName);


                var asm = typeof(Azure.Core.TokenRequestContext).Assembly;
                Console.WriteLine(asm.FullName);

                IEnumerable<TDatabaseObject> entities = sqlQueryService.QueryAndSort(queryModel, queryExecutor, Math.Abs(maxTotalNumberOfElements), orderFirst, sortModel);
                IQueryable<TBusinessObject> businessObjects = adapter.Convert(entities).AsQueryable();
                //IEnumerable<TBusinessObject> businessObjects = adapter.Convert(entities);
                return businessObjects.ToList();
            }
        
    }
}
