using GlowCoreJsonQuery.Exceptions;
using GlowCoreJsonQuery.Query.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GlowCoreJsonQuery.Sort
{
    public class SortModelConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IQueryModel);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            SortModel sortModel = new SortModel();

            JToken root = JToken.Load(reader);

            if (root.Type == JTokenType.Array)
            {
                foreach (JToken child in root.Children())
                {
                    List<SortColumn> sortColumns = CreateSortColumnsForProperties(child);
                    sortModel.SortColumns.AddRange(sortColumns);
                }
            }
            else
            {
                List<SortColumn> sortColumns = CreateSortColumnsForProperties(root);
                sortModel.SortColumns.AddRange(sortColumns);
            }

            return sortModel;
        }

        private List<SortColumn> CreateSortColumnsForProperties(JToken child)
        {
            List<SortColumn> sortColumns = new();

            foreach (JProperty grandchild in child.Children<JProperty>())
            {
                SortColumn sortColumn = new SortColumn
                {
                    FieldName = grandchild.Name,
                    Direction = InterpretDirection(grandchild.Value)
                };

                sortColumns.Add(sortColumn);
            }

            return sortColumns;
        }

        private Direction InterpretDirection(JToken token)
        {
            if (token.Type == JTokenType.Integer)
            {
                int directionInt = token.ToObject<int>();

                return directionInt switch
                {
                    > 0 => Direction.ASCENDING,
                    < 0 => Direction.DESCENDING,
                    _ => throw new JsonReadException("Cannot interpret sort direction.")
                };
            }

            string directionString = token.ToString().ToLowerInvariant();

            return directionString switch
            {
                "ascending" => Direction.ASCENDING,
                "asc" => Direction.ASCENDING,
                "descending" => Direction.DESCENDING,
                "desc" => Direction.DESCENDING,
                _ => Direction.ASCENDING
            };
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new InvalidOperationException("Use default serialization.");
        }
    }
}
