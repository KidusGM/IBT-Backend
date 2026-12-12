
using MicroFinance.Api.DTOs.Pagination;

namespace MicroFinance.Api.Services
{
    public static class PaginationService
    {
        private const int MaximumPageSize = 100;

        public static PagedResponse<T> Paginate<T>(
            IEnumerable<T> source,
            int pageNumber,
            int pageSize)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, MaximumPageSize);

            var records = source.ToList();

            int totalRecords = records.Count;

            var data = records
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResponse<T>(
                data,
                pageNumber,
                pageSize,
                totalRecords);
        }
    }
}
