using Microsoft.EntityFrameworkCore;

namespace GlowCoreAPI.Application.Abstractions
{
    public interface ITableMetadataProvider
    {
        string GetTableName(Type entityType, DbContext context);
        string GetQualifiedTableName(Type entityType, DbContext context);
        (string schema, string tableName) GetSchemaAndTableName(Type entityType, DbContext context);
    }
}
