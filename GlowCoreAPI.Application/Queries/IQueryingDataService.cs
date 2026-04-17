using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Application.Interface
{
    public interface IQueryingDataService<TBusinessObject, TKey> : IEntityService<TBusinessObject, TKey>
    {
        List<TBusinessObject> QueryAndSort(IQueryModel queryModel, SortModel sortModel);

        List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool selectDistinct);
    }
}
