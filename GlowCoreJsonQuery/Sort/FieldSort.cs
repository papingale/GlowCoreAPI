using System;
using System.Collections.Generic;
using System.Text;

namespace GlowCoreJsonQuery.Sort
{
    public class SortColumn
    {
        public string FieldName { get; set; }
        public Direction Direction { get; set; }

    }

    public enum Direction
    {
        ASCENDING = 1,
        DESCENDING = -1
    };
}
