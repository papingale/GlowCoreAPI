
using GlowCoreAPI.Application.Abstractions;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Service;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace GlowCoreAPI.Infrastructure.Querying
{
    

    public class DbContextSqlQueryExecutor<TEntity, TContext> : ISqlQueryExecutor<TEntity>
        where TEntity : class, new()
        where TContext : DbContext
    {
        private readonly TContext _context;
        private readonly ITableMetadataProvider _tableMetadataProvider;
        public DbContextSqlQueryExecutor(TContext context,
             ITableMetadataProvider tableMetadataProvider)
        {
            _context = context;

            _tableMetadataProvider = tableMetadataProvider;
        }

        public IEnumerable<TEntity> ExecuteQuery(string sqlStatement, DbParameter[] sqlStatementParameters)
        {
            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = sqlStatement;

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

        public string GetTableName()
        {
            return _tableMetadataProvider.GetQualifiedTableName(typeof(TEntity), _context);
        }

        private void MapReaderToEntity(DbDataReader reader, TEntity entity)
        {
            var props = typeof(TEntity).GetProperties();

            foreach (var prop in props)
            {
                if (!reader.HasColumn(prop.Name) || reader[prop.Name] is DBNull)
                    continue;

                prop.SetValue(entity, reader[prop.Name]);
            }
        }

        
    }

    //public static class DbDataReaderExtensions
    //{
    //    public static bool HasColumn(this DbDataReader reader, string columnName)
    //    {
    //        for (int i = 0; i < reader.FieldCount; i++)
    //        {
    //            if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
    //                return true;
    //        }

    //        return false;
    //    }
    //}
}
