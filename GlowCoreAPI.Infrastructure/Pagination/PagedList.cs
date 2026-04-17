namespace GlowCoreAPI.Infrastructure.Pagination
{
    public class PagedList<T>
    {
        public int Offset { get; }

        public int Limit { get; }

        public int TotalNumberOfElements { get; }

        public int NumberOfElements { get; }

        public List<T> Elements { get; }

        public PagedList(List<T> Elements, int Offset, int Limit, int TotalNumberOfElements)
        {
            this.Offset = Offset;
            this.Limit = Limit;
            this.TotalNumberOfElements = TotalNumberOfElements;
            this.NumberOfElements = Elements.Count;
            this.Elements = Elements;
        }
    }
}
