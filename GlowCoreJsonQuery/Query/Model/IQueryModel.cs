using Newtonsoft.Json;
using System.Collections.Generic;

namespace GlowCoreJsonQuery.Query.Model
{

    [JsonConverter(typeof(QueryModelConverter))]
    public interface IQueryModel
    {
        List<string> GetFieldNames();
    }
}