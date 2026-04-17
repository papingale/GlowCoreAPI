
using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{
    public class InOperator : IOperatorOrValue
    {
        [JsonProperty("$in")]
        public List<IValue> In { get; set; }
    }
}