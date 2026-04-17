namespace GlowCoreAPI.Domain.Interfaces
{
    public interface IDatabaseObject<TKey>
    {
        TKey Key { get; set; }
    }
}
