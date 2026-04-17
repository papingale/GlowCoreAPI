using GlowCoreAPI.Application.Abstractions;
using GlowCoreJsonQuery.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data.Common;
namespace GlowCoreAPI.Infrastructure.Querying
{
    

    public class DynamicGuidDbContextSqlQueryExecutor<TEntity, TContext> : ISqlQueryExecutor<TEntity>
        where TEntity : class, new()
        where TContext : Microsoft.EntityFrameworkCore.DbContext
    {
        private readonly TContext _context;
        private readonly List<ColumnMapping> _specialColumnMappings;
        private readonly ITableMetadataProvider _tableMetadataProvider;
        public DynamicGuidDbContextSqlQueryExecutor(TContext context,
             ITableMetadataProvider tableMetadataProvider)
        {
            _context = context;

            _tableMetadataProvider = tableMetadataProvider;
        }

        public IEnumerable<TEntity> ExecuteQuery(string sqlStatement, DbParameter[] sqlStatementParameters)
        {
            // Inject a dynamic GUID column
            string statement = sqlStatement.Replace(" FROM", ", NEWID() AS dynGUID FROM");

            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = statement;

            if (sqlStatementParameters != null)
            {
                foreach (var p in sqlStatementParameters)
                    command.Parameters.Add(p);
            }

            if (command.Connection.State != System.Data.ConnectionState.Open)
                command.Connection.Open();

            using var reader = command.ExecuteReader();

            var results = new List<TEntity>();

            while (reader.Read())
            {
                var entity = new TEntity();
                MapReaderToEntity(reader, entity);
                results.Add(entity);
            }

            return results;
        }

        // Reads DbDataReader -> maps into entity by property name
        private void MapReaderToEntity(DbDataReader reader, TEntity entity)
        {
            var props = typeof(TEntity).GetProperties();

            foreach (var prop in props)
            {
                if (!reader.HasColumn(prop.Name))
                    continue;

                var value = reader[prop.Name];
                if (value == DBNull.Value)
                    continue;

                prop.SetValue(entity, value);
            }
        }

        public string GetTableName()
        {
            // EF Core version, direct access to DbContext
            return _tableMetadataProvider.GetQualifiedTableName(typeof(TEntity), _context);
            //return TableNameFinder.GetQualifiedTableName(typeof(TEntity), _context);
        }
    }

    //public static class DbDataReaderExtensions
    //{
    //    public static bool HasColumn(this DbDataReader reader, string name)
    //    {
    //        for (int i = 0; i < reader.FieldCount; i++)
    //        {
    //            if (reader.GetName(i).Equals(name, StringComparison.OrdinalIgnoreCase))
    //                return true;
    //        }
    //        return false;
    //    }
    //}
}
