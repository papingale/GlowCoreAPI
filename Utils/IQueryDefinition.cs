using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Utils
{
    public interface IQueryDefinition
    {
        IQueryModel QueryModel { get; }
        SortModel SortModel { get; }
        bool Paging { get; }
        int Limit { get; }
        int Offset { get; }
        string Fields { get; }
        bool IsFieldSelection { get; }
        bool Distinct { get; }
        bool OrderFirst { get; }
        int Total { get; }
    }
}