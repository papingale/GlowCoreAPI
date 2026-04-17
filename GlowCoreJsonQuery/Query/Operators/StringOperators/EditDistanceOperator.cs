using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.StringOperators
{
    public class EditDistanceOperator : IOperatorOrValue
    {
        [JsonProperty("$value")]
        public string Value { get; set; }

        [JsonProperty("$max")]
        public int MaximumDistance { get; set; }

    }
}