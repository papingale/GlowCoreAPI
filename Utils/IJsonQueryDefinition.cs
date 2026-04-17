using GlowCoreJsonQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
namespace GlowCoreAPI.Utils
{
    public interface IJsonQueryDefinition
    {
        IQueryModel QueryModel { get; }
        SortModel SortModel { get; }
        bool OrderFirst { get; }
        int Total { get; }
    }
}
