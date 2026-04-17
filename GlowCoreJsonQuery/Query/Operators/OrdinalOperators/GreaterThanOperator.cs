using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.OrdinalOperators
{
    public class GreaterThanOperator : IOperatorOrValue
    {

        public GreaterThanOperator() { }

        public GreaterThanOperator(IOrdinalValue ordinalValue)
        {
            GreaterThan = ordinalValue;
        }

        [JsonProperty("$gt")]
        public IOrdinalValue GreaterThan { get; set; }
    }
}