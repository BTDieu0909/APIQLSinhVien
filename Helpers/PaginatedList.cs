using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIQLSinhVien.Helpers
{
    public class PaginatedList<T> : List<T>
    {
        public int TotalCount { get; private set; }
        public int PageIndex { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public PaginatedList(List<T> items, int totalCount, int pageIndex, int pageSize)
        {
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
            AddRange(items);
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var totalCount = await source.CountAsync();
            var items = await GetPagedItemsAsync(source, pageIndex, pageSize);
            return new PaginatedList<T>(items, totalCount, pageIndex, pageSize);
        }

        private static async Task<List<T>> GetPagedItemsAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var skip = (pageIndex - 1) * pageSize;
            return await source.Skip(skip).Take(pageSize).ToListAsync();
        }
    }
}
