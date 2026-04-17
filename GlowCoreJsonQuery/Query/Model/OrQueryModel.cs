using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowCoreJsonQuery.Query.Model
{
    public class OrQueryModel : IQueryModel
    {
        [JsonProperty("$or")]
        public List<IQueryModel> Or { get; set; } = new List<IQueryModel>();

        public List<string> GetFieldNames()
        {
            List<string> fieldNames = new List<string>();
            foreach (IQueryModel query in Or)
            {
                fieldNames.AddRange(query.GetFieldNames());
            }
            return fieldNames;
        }
        
    }
}
