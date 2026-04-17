using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowCoreJsonQuery.Query.Model
{
    public class AndQueryModel : IQueryModel
    {
        [JsonProperty("$and")]
        public List<IQueryModel> And { get; set; } = new List<IQueryModel>();

        public List<string> GetFieldNames()
        {
            List<string> fieldNames = new List<string>();
            foreach (IQueryModel query in And)
            {
                fieldNames.AddRange(query.GetFieldNames());
            }
            return fieldNames;
        }
    }
}
