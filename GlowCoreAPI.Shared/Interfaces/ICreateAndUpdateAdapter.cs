namespace GlowCoreAPI.Shared.Interfaces
{
    public interface ICreateAndUpdateAdapter<TDto, TDatabaseObject>
    {
        TDatabaseObject Convert(TDto dto);

        List<TDatabaseObject> Convert(List<TDto> dtos);

        IEnumerable<TDatabaseObject> Convert(IEnumerable<TDto> dtos);
    }
}
