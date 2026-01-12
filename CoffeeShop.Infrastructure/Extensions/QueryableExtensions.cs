using CoffeeShop.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Infrastructure.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            FilterBaseDto filter)
        {
            // Keyword search
            if (!string.IsNullOrEmpty(filter.Keyword) &&
                !string.IsNullOrEmpty(filter.KeywordField))
            {
                var prop = typeof(T).GetProperty(filter.KeywordField);
                if (prop != null && prop.PropertyType == typeof(string))
                {
                    query = query.Where(e =>
                        EF.Property<string>(e, filter.KeywordField).Contains(filter.Keyword));
                }
            }

            // Sort
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                query = filter.Desc
                    ? query.OrderByDescending(e => EF.Property<object>(e, filter.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, filter.SortBy));
            }

            // Total before paging
            var total = await query.CountAsync();

            // Paging
            int skip = (filter.PageIndex - 1) * filter.PageSize;
            var items = await query.Skip(skip).Take(filter.PageSize).ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                TotalRecords = total,
                PageIndex = filter.PageIndex,
                PageSize = filter.PageSize
            };
        }
    }
}
