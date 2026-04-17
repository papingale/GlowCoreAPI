using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text.Json.Serialization;

namespace GlowCoreJsonQuery.Helper
{
   

    public class FieldMapper<TDto, TEntity> : ITypedFieldMapper<TDto, TEntity>
    {
        private readonly Dictionary<PropertyInfo, PropertyInfo> fieldMapping = new();
        private readonly PropertyInfo[] dtoProperties;
        private readonly PropertyInfo[] entityProperties;

        public FieldMapper()
        {
            dtoProperties = typeof(TDto).GetProperties();
            entityProperties = typeof(TEntity).GetProperties();
        }

        public string GetSelectExpression()
        {
            return GetInnerSelectExpression();
        }

        public string GetOuterSelectExpression()
        {
            return string.Join(",",
                fieldMapping.Values.Select(f => DecorateDatabaseField(ResolveColumnAnnotation(f))));
        }

        public string GetInnerSelectExpression()
        {
            return string.Join(",",
                fieldMapping.Values.Select(f => DecorateDatabaseField(ResolveColumnAnnotation(f).Item1)));
        }

        public (string, string) GetMappedFieldAndValue(string field, string value)
        {
            return MapFieldAndValue<string, string>(field, value, v => v);
        }

        public (string, long?) GetMappedFieldAndValue(string field, long? value)
        {
            return MapFieldAndValue<long?, long?>(field, value, v => v);
        }

        public (string, byte?) GetMappedFieldAndValue(string field, bool value)
        {
            return MapFieldAndValue<bool, byte?>(field, value, v => v ? (byte)1 : (byte)0);
        }

        public (string, byte?) GetMappedFieldAndValue(string field, bool? value)
        {
            return MapFieldAndValue<bool?, byte?>(field, value, v =>
            {
                if (!v.HasValue) return null;
                return v.Value ? (byte)1 : (byte)0;
            });
        }

        public (string, DateTime?) GetMappedFieldAndValue(string field, DateTime? value)
        {
            return MapFieldAndValue<DateTime?, DateTime?>(field, value, v => v);
        }

        public (string, float?) GetMappedFieldAndValue(string field, float? value)
        {
            return MapFieldAndValue<float?, float?>(field, value, v => v);
        }

        protected void RegisterFieldMapping(Dictionary<string, string> fieldMappingDictionary)
        {
            foreach (var field in fieldMappingDictionary.Keys)
            {
                var sourceInfo = dtoProperties.FirstOrDefault(p => p.Name == field);
                var destinationInfo = entityProperties.FirstOrDefault(p => p.Name == fieldMappingDictionary[field]);

                if (sourceInfo == null)
                {
                    throw new Exception(
                        $"Register mapping for '{field}' -> '{fieldMappingDictionary[field]}' failed: DTO field '{field}' does not exist");
                }

                if (destinationInfo == null)
                {
                    throw new Exception(
                        $"Register mapping for '{field}' -> '{fieldMappingDictionary[field]}' failed: Entity field '{fieldMappingDictionary[field]}' does not exist");
                }

                fieldMapping.Add(sourceInfo, destinationInfo);
            }
        }

        private (PropertyInfo, PropertyInfo) GetMapping(string field)
        {
            var sourceInfo = fieldMapping.Keys.FirstOrDefault(p => ResolveJsonPropertyAnnotation(p) == field);

            if (sourceInfo != null)
            {
                return (sourceInfo, fieldMapping[sourceInfo]);
            }

            throw new Exception($"Mapping for field '{field}' unknown");
        }

        private (string, U) MapFieldAndValue<T, U>(string field, T value, Func<T, U> func)
        {
            var (sourceInfo, destinationInfo) = GetMapping(field);
            return (DecorateDatabaseField(ResolveColumnAnnotation(destinationInfo).Item1), func(value));
        }

        private Tuple<string, string> ResolveColumnAnnotation(PropertyInfo propertyInfo)
        {
            var columnName = propertyInfo
                .GetCustomAttributes<ColumnAttribute>()
                .Select(a => a.Name)
                .FirstOrDefault(n => n != null) ?? propertyInfo.Name;

            return new(columnName, propertyInfo.Name);
        }


      

    private string ResolveJsonPropertyAnnotation(PropertyInfo propertyInfo)
    {
        return propertyInfo
            .GetCustomAttributes<JsonPropertyNameAttribute>()
            .Select(a => a.Name)
            .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))
            ?? propertyInfo.Name;
    }

    private string DecorateDatabaseField(string field)
        {
            return DecorateDatabaseField(new Tuple<string, string>(field, field));
        }

        private string DecorateDatabaseField(Tuple<string, string> field)
        {
            return $"[{field.Item1}]" +
                   (field.Item1 == field.Item2 ? "" : $" AS [{field.Item2}]");
        }
    }
}
