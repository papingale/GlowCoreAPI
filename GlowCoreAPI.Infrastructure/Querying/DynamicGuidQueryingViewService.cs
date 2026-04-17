using GlowCoreAPI.Application.Abstractions;
using GlowCoreAPI.Application.Querying;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Service;
using GlowCoreJsonQuery.Sort;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace GlowCoreAPI.Infrastructure.Querying
{
    public class DynamicGuidQueryingViewService<TBusinessObject, TView, TKey>
        : IQueryingViewService<TBusinessObject, TKey>
        where TView : class, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly QueryService<TBusinessObject> _queryService;
        private readonly DbContext _context;
        private readonly IAdapter<TBusinessObject, TView> _adapter;
        private readonly ITableMetadataProvider _tableMetadataProvider;
        private readonly string _viewName;

        public DynamicGuidQueryingViewService(
            DbContext context,
            IAdapter<TBusinessObject, TView> adapter,
            QueryService<TBusinessObject> queryService,
            ITableMetadataProvider tableMetadataProvider)
        {
            _context = context;
            _adapter = adapter;
            _queryService = queryService;
            _tableMetadataProvider = tableMetadataProvider;

            _viewName =
                _tableMetadataProvider.GetQualifiedTableName(typeof(TView), context);
        }

        public List<TBusinessObject> QueryAndSort(
            IQueryModel queryModel,
            SortModel sortModel)
        {
            var sql = $"SELECT * FROM {_viewName}";
            var views = ExecuteSqlQuery(sql);

            var bos = _adapter.Convert(views).ToList();
            return _queryService
                .QueryAndSort(bos.AsQueryable(), queryModel, sortModel)
                .ToList();
        }

        public List<IDictionary<string, object>> QuerySortAndSelect(
            IQueryModel queryModel,
            SortModel sortModel,
            string fields,
            bool selectDistinct)
        {
            var queried = QueryAndSort(queryModel, sortModel);
            return FieldSelector<TBusinessObject>
                .Select(queried, fields, selectDistinct)
                .ToList();
        }

        private List<TView> ExecuteSqlQuery(string sql)
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = sql;

            if (cmd.Connection.State != System.Data.ConnectionState.Open)
                cmd.Connection.Open();

            using var reader = cmd.ExecuteReader();
            var list = new List<TView>();

            while (reader.Read())
            {
                var view = new TView();
                MapReaderToEntity(reader, view);
                list.Add(view);
            }

            return list;
        }

        private static void MapReaderToEntity(DbDataReader reader, TView entity)
        {
            foreach (var prop in typeof(TView).GetProperties())
            {
                if (!reader.HasColumn(prop.Name))
                    continue;

                var value = reader[prop.Name];
                if (value == DBNull.Value)
                    continue;

                prop.SetValue(entity, value);
            }
        }
    }
}