using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.OrdinalOperators
{
    public class LessThanOrEqualOperator : IOperatorOrValue
    {
        [JsonProperty("$lte")]
        public IOrdinalValue LessThanOrEqual { get; set; }
    }
}