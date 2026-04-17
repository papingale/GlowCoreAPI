using GlowCoreAPI.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GlowCoreAPI.Infrastructure.Querying
{
    public sealed class EfTableMetadataProvider : ITableMetadataProvider
    {
        public string GetTableName(Type entityType, DbContext context)
        {
            var entityTypeMetadata = FindEntityType(entityType, context);

            return entityTypeMetadata.GetTableName()
                   ?? entityType.Name;
        }

        public string GetQualifiedTableName(Type entityType, DbContext context)
        {
            var entityTypeMetadata = FindEntityType(entityType, context);

            var schema = entityTypeMetadata.GetSchema() ?? "dbo";
            var table = entityTypeMetadata.GetTableName() ?? entityType.Name;

            return $"{schema}.{table}";
        }

        public (string schema, string tableName) GetSchemaAndTableName(
            Type entityType,
            DbContext context)
        {
            var entityTypeMetadata = FindEntityType(entityType, context);

            return (
                entityTypeMetadata.GetSchema() ?? "dbo",
                entityTypeMetadata.GetTableName() ?? entityType.Name
            );
        }

        private static IEntityType FindEntityType(Type clrType, DbContext context)
        {
            var entityType = context.Model.FindEntityType(clrType);

            if (entityType == null)
            {
                throw new InvalidOperationException(
                    $"Entity type '{clrType.Name}' is not part of DbContext '{context.GetType().Name}'.");
            }

            return entityType;
        }
    }
}
