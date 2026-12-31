namespace MicroFinance.Api.DTOs.Pagination
{
    public class PagedResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public List<T> Data { get; set; } = new List<T>();

        public PagedResponse(
            List<T> data,
            int pageNumber,
            int pageSize,
            int totalRecords)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;

            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize);
        }
    }
}