



using GlowCoreAPI.Domain.Exceptions;

namespace GlowCoreAPI.Infrastructure.Pagination
{ 
    public class Pager<T>
    {
        public static PagedList<T> ListToPagedList(List<T> elements, int offset, int limit)
        {
            if (offset <= elements.Count)
            {
                int count = CalculateGetRangeCount(offset, limit, elements.Count);

                List<T> pagedList = new List<T>(elements.GetRange(offset, count));

                return new PagedList<T>(pagedList, offset, limit, elements.Count);
            }
            else
            {
                throw new PageOffsetOutOfBoundsException();
            }
        }

        private static int CalculateGetRangeCount(int offset, int limit, int totalNumberOfElements)
        {
            if ((offset + limit) > totalNumberOfElements || limit == 0)
            {
                return totalNumberOfElements - offset;
            }

            return limit;
        }
    }
}
