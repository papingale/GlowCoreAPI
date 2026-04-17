

namespace GlowCoreAPI.Shared.Interfaces
{
    public interface IAdapter<TDto, TDatabaseObject> : IReadAdapter<TDto, TDatabaseObject>, ICreateAndUpdateAdapter<TDto, TDatabaseObject>
    {
    }
}
