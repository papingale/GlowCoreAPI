using GlowCoreJsonQuery.Exceptions;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
namespace GlowCoreJsonQuery.Service
{
    public class PropertyInfoRetreiver
    {
        public PropertyInfo GetPropertyInfoOf(Type theType, string propertyName)
        {
            PropertyInfo propertyInfo = theType.GetProperties().Where(p => ResolveJsonPropertyAnnotation(p).Equals(propertyName)).DefaultIfEmpty(null).First();
            if (propertyInfo == null)
            {
                string validProperties = string.Join(",", theType.GetProperties().Select(p => "'" + ResolveJsonPropertyAnnotation(p) + "'"));
                throw PropertyRetreivalException.ForProperty(propertyName).WithValidProperties(validProperties);
            }
            return propertyInfo;
        }
        public Type GetPropertyTypeOf(Type theType, string propertyName)
        {
            PropertyInfo info = GetPropertyInfoOf(theType, propertyName);
            return info.PropertyType;
        }

        private string ResolveJsonPropertyAnnotation(PropertyInfo propertyInfo)
        {
            return propertyInfo
                .GetCustomAttributes<JsonPropertyNameAttribute>()
                .Select(a => a.Name)
                .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))
                ?? propertyInfo.Name;
        }

    }
}
