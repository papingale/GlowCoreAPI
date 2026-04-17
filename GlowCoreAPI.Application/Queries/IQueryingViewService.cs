using GlowCoreAPI.Domain.Interfaces;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;

namespace GlowCoreAPI.Application.Querying
{
    public interface IQueryingViewService<TBusinessObject,TKey>
        where TBusinessObject : IBusinessObject<TKey>
    {
        List<TBusinessObject> QueryAndSort(
            IQueryModel model,
            SortModel sort);

        List<IDictionary<string, object>> QuerySortAndSelect(
            IQueryModel model,
            SortModel sort,
            string fields,
            bool distinct);
    }
}
