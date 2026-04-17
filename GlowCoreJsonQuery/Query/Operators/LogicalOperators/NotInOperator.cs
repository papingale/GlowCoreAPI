using GlowCoreJsonQuery.Query.Values;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowCoreJsonQuery.Query.Operators.LogicalOperators
{
    public class NotInOperator : IOperatorOrValue
    {
        [JsonProperty("$nin")]
        public List<IValue> NotIn { get; set; }
    }
}
