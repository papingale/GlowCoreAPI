namespace GlowCoreAPI.Domain.Interfaces
{

    public interface IBusinessObject<TKey>
    {
        TKey Key { get; set; }
    }

}
