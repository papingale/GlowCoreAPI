namespace GlowCoreAPI.Shared.Interfaces
{
    public interface IReadAdapter<TDto, TDatabaseObject>
    {
        TDto Convert(TDatabaseObject entity);
        List<TDto> Convert(List<TDatabaseObject> entities);
        IEnumerable<TDto> Convert(IEnumerable<TDatabaseObject> entities);
    }
}
