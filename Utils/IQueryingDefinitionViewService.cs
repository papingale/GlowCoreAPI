
using GlowCoreAPI.Application.Querying;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Utils;
using GlowCoreJsonQuery.Query.Model;

namespace GlowCoreAPI.Application.Interface
{
    public interface IQueryingDefinitionViewService<TBusinessObject, TKey>
        : IQueryingViewService<TBusinessObject, TKey>
        where TBusinessObject : class, IBusinessObject<TKey>
    {
        List<TBusinessObject> QueryAndSort(IQueryDefinition queryDefinition);

        List<IDictionary<string, object>> QuerySortAndSelect(
            IQueryDefinition queryDefinition);
    }
}
