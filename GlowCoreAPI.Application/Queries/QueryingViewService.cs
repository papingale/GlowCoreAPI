
//using MunichRe.RestApiBase.Utils;

using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Application.Querying;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Service;
using GlowCoreJsonQuery.Sort;
using Microsoft.EntityFrameworkCore;

namespace GlowCoreAPI.Application.Queries
{

    public class QueryingViewService<TBusinessObject, TView, TKey>
        : IQueryingViewService<TBusinessObject, TKey>
        where TView : class, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly DbContext _context;
        private readonly IAdapter<TBusinessObject, TView> _adapter;
        private readonly QueryService<TBusinessObject> _queryService;

        public QueryingViewService(
            DbContext context,
            IAdapter<TBusinessObject, TView> adapter,
            QueryService<TBusinessObject> queryService)
        {
            _context = context;
            _adapter = adapter;
            _queryService = queryService;
        }

        public List<TBusinessObject> QueryAndSort(
            IQueryModel queryModel,
            SortModel sortModel)
        {
            var databaseObjects =
                _context.Set<TView>().AsNoTracking().ToList();

            var businessObjects =
                _adapter.Convert(databaseObjects).ToList();

            return _queryService
                .QueryAndSort(businessObjects.AsQueryable(), queryModel, sortModel)
                .ToList();
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(
            IQueryModel queryModel,
            SortModel sortModel,
            string fields,
            bool selectDistinct)
        {
            var databaseObjects =
                _context.Set<TView>().AsNoTracking().ToList();

            var businessObjects =
                _adapter.Convert(databaseObjects).ToList();

            var queried =
                _queryService.QueryAndSort(
                    businessObjects.AsQueryable(), queryModel, sortModel)
                .ToList();

            return FieldSelector<TBusinessObject>
                .Select(queried, fields, selectDistinct)
                .ToList();
        }
    }
}
