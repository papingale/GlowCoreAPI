

using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Application.Interface
{
    public interface ISqlQueryingDataService<TBusinessObject, TKey> : IQueryingDataService<TBusinessObject, TKey>
    {
        List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel, int maxTotalNumberOfElements);

        List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool selectDistinct, int maxTotalNumberOfElements);

        List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel, int maxTotalNumberOfElements, bool orderFirst);

    }

}
