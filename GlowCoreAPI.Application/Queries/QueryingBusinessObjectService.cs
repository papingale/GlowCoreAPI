using GlowCoreAPI.Application.Command;
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Service;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Application.Queries
{
    public class QueryingBusinessObjectService<TBusinessObject, TDatabaseObject, TKey>
        : BusinessObjectService<TBusinessObject, TDatabaseObject, TKey>,
          IQueryingDefinitionDataService<TBusinessObject,TKey>
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly QueryService<TBusinessObject> _queryService;
        private readonly ICrudRepository<TDatabaseObject, TKey> _repository;
        private readonly IAdapter<TBusinessObject, TDatabaseObject> _adapter;

        public QueryingBusinessObjectService(
            ICrudRepository<TDatabaseObject, TKey> repository,
            IAdapter<TBusinessObject, TDatabaseObject> adapter,
            QueryService<TBusinessObject> queryService)
            : base(repository, adapter)
        {
            _queryService = queryService;
            _repository = repository;
            _adapter = adapter;
        }

        public List<TBusinessObject> QueryAndSort(
            IQueryModel queryModel,
            SortModel sortModel)
        {
            var dbObjects = _repository.GetAll();
            var businessObjects = _adapter.Convert(dbObjects).ToList();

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
            var dbObjects = _repository.GetAll();
            var businessObjects = _adapter.Convert(dbObjects).ToList();

            var queried = _queryService
                .QueryAndSort(businessObjects.AsQueryable(), queryModel, sortModel)
                .ToList();

            return FieldSelector<TBusinessObject>
                .Select(queried, fields, selectDistinct)
                .ToList();
        }
    }

}
