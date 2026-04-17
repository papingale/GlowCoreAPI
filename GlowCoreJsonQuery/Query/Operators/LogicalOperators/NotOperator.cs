using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{

    public class NotOperator : IOperatorOrValue
    {
        public NotOperator() { }

        public NotOperator(IOperatorOrValue not)
        {
            Not = not;
        }

        [JsonProperty("$not")]
        public IOperatorOrValue Not { get; set; }
    }
}