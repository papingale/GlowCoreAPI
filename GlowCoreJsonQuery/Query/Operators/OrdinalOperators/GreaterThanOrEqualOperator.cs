using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.OrdinalOperators
{
    public class GreaterThanOrEqualOperator : IOperatorOrValue
    {
        [JsonProperty("$gte")]
        public IOrdinalValue GreaterThanOrEqual { get; set; }
    }
}