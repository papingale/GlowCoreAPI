
using GlowCoreJsonQuery.Query.Operators;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Model
{
    [JsonConverter(typeof(FieldQueryConverter))]

    public class FieldQuery : IQueryModel
    {
        public string FieldName { get; set; }
        public IOperatorOrValue FieldOperator { get; set; }
        public DataType? DataType { get; set; }

        public bool caseSensitive { get; set; } = false;

        public List<string> GetFieldNames()
        {
            return new List<string>() { FieldName };
        }
    }

    
}