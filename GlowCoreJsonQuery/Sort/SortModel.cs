using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GlowCoreJsonQuery.Sort
{
    [JsonConverter(typeof(SortModelConverter))]
    public class SortModel
    {
        public SortModel()
        {
            SortColumns = new List<SortColumn>();
        }

        public List<SortColumn> SortColumns { get; set; }

    }
}
