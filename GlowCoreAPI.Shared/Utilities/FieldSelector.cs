using Newtonsoft.Json;
using System.Reflection;

namespace GlowCoreAPI.Shared.Utilities
{
    public class FieldSelector<T> where T : new()
    {
        public static IEnumerable<IDictionary<string, object>> Select(IEnumerable<T> businessObjects, string selectedFields, bool distinctMode)
        {
            IEnumerable<Tuple<PropertyInfo, string>> properties = GatherProperties(selectedFields);
            IEnumerable<IDictionary<string, object>> selectedElements = businessObjects.Select(bo =>
            {
                IDictionary<string, object> result = new Dictionary<string, object>();
                foreach (var property in properties)
                {
                    if (!result.ContainsKey(property.Item2))
                    {
                        result.Add(property.Item2, property.Item1.GetValue(bo));
                    }
                }
                ;
                return result;
            });

            if (distinctMode)
            {
                selectedElements = selectedElements.Distinct(new EqualityComparer());
            }
            return selectedElements;
        }

        private static IEnumerable<Tuple<PropertyInfo, string>> GatherProperties(string selectedFields)
        {
            List<PropertyInfo> properties = new T().GetType().GetProperties().ToList();
            List<Tuple<PropertyInfo, string>> extendedProperties = properties.ConvertAll(p =>
            {
                string propertyName = p.GetCustomAttributes<JsonPropertyAttribute>().ToList().ConvertAll(a => a.PropertyName).DefaultIfEmpty(p.Name).First();
                return new Tuple<PropertyInfo, string>(p, propertyName);
            });

            if (string.IsNullOrEmpty(selectedFields))
            {
                return extendedProperties;
            }
            IEnumerable<string> fieldset = selectedFields.Split(',').Select(x => x.Trim());
            return extendedProperties.Where(ep => fieldset.Contains(ep.Item2));
        }

        internal sealed class EqualityComparer : IEqualityComparer<IDictionary<string, object>>
        {
            public bool Equals(IDictionary<string, object> x, IDictionary<string, object> y)
            {
                if (x.Count != y.Count) return false;

                foreach (var pair in x)
                {
                    if (!y.ContainsKey(pair.Key)) return false;

                    if (x[pair.Key] == null)
                    {
                        if (y[pair.Key] == null)
                            return true;
                        else
                        {
                            return false;
                        }
                    }

                    if (!x[pair.Key].Equals(y[pair.Key])) return false;
                }

                return true;
            }

            public int GetHashCode(IDictionary<string, object> obj)
            {
                return 0;
            }
        }

    }


}
