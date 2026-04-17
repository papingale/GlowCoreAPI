
using GlowCoreAPI.Domain.Interfaces;

namespace GlowCoreAPI.Utils
{
    public interface IJsonQueryService<TBusinessObject,TKey>
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        IEnumerable<TBusinessObject> QueryAndSort(IJsonQueryDefinition queryDefinition);
    }


    public class JsonQueryService<TBusinessObject, TKey>
        : IJsonQueryService<TBusinessObject, TKey>
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        public IEnumerable<TBusinessObject> QueryAndSort(IJsonQueryDefinition queryDefinition)
        {
            return Enumerable.Empty<TBusinessObject>();
        }
    }

}
