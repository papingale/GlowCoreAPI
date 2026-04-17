using Newtonsoft.Json;

namespace GlowCoreJsonQuery.Query.Operators.StringOperators
{
    public class LikeOperator : IOperatorOrValue
    {

        public LikeOperator() { }

        public LikeOperator(string like)
        {
            Like = like;
        }

        [JsonProperty("$regex")]
        public string Like { get; set; }

    }
}