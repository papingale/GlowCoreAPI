namespace GlowCoreAPI.Domain.Exceptions
{
    public class PageOffsetOutOfBoundsException : Exception
    {
        public PageOffsetOutOfBoundsException()
            : base("Page offset is out of bounds.")
        { }
    }
}
