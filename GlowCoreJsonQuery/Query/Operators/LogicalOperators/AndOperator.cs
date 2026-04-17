using Newtonsoft.Json;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{
    public class AndOperator : IOperatorOrValue
    {
        [JsonProperty("$and")]
        public List<IOperatorOrValue> ListOfValues { get; set; }
    }
}