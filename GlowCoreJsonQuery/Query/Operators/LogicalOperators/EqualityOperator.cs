using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{
    public class EqualityOperator : IOperatorOrValue
    {
        public EqualityOperator() { }

        public EqualityOperator(IOperatorOrValue value)
        {
            IsEqual = value;
        }

        [JsonProperty("$eq")]
        public IOperatorOrValue IsEqual { get; set; }
    }
}