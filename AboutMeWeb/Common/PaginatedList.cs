using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Common
{
    public class PaginatedList<T>
    {
        public PaginatedList(List<T> items, int totalCount, int pageIndex, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            TotalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        }

        public List<T> Items { get; }

        public int TotalCount { get; }

        public int PageIndex { get; }

        public int TotalPages { get; }

        public bool HasPreviousPage => PageIndex > 1;

        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            if (pageSize < 1)
            {
                pageSize = 1;
            }

            var totalCount = await source.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            pageIndex = Math.Clamp(pageIndex, 1, totalPages);

            var items = await source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, totalCount, pageIndex, pageSize);
        }
    }
}
