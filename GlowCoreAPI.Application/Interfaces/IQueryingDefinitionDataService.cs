using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Application.Querying;

namespace GlowCoreAPI.Application.Interface
{
    public interface IQueryingDefinitionDataService<TBusinessObject, TKey>
        : IEntityService<TBusinessObject, TKey>,
          IQueryingViewService<TBusinessObject, TKey>
        where TBusinessObject : class, IBusinessObject<TKey>
    {
    }
}