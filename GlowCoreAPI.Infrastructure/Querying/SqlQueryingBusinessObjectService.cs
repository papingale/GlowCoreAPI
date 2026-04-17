using System.Collections.Generic;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Application.Querying
{
    public interface ISqlQueryingDataService<TBusinessObject, TKey>
        : IQueryingDataService<TBusinessObject, TKey>
    {
        List<TBusinessObject> QueryAndSort(
            IQueryModel queryModel,
            SortModel sortModel,
            int maxTotalNumberOfElements);

        List<IDictionary<string, object>> QuerySortAndSelect(
            IQueryModel queryModel,
            SortModel sortModel,
            string fields,
            bool selectDistinct,
            int maxTotalNumberOfElements);

        List<TBusinessObject> QueryAndSort(
            IQueryModel queryModel,
            SortModel sortModel,
            int maxTotalNumberOfElements,
            bool orderFirst);
    }

    public interface IQueryingDataService<TBusinessObject, TKey>
    {
        // marker / base interface for querying use-cases
    }
}