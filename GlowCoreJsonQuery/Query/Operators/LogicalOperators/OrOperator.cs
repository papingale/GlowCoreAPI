using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{
    public class OrOperator : IOperatorOrValue
    {
        public OrOperator()
        {
        }

        public OrOperator(params IOperatorOrValue[] operatorsOrValues)
        {
            ListOfValues = operatorsOrValues.ToList();
        }

        [JsonProperty("$or")]
        public List<IOperatorOrValue> ListOfValues { get; set; }
    }
}