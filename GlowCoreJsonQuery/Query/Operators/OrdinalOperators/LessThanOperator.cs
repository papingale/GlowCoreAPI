using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.OrdinalOperators
{
    public class LessThanOperator : IOperatorOrValue
    {
        [JsonProperty("$lt")]
        public IOrdinalValue LessThan { get; set; }
    }
}