using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowCoreJsonQuery.Query.Model
{
    public class EmptyQueryModel : IQueryModel
    {
        public List<string> GetFieldNames()
        {
            return new List<string>();
        }
    }
}
