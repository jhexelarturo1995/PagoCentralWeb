namespace PagoCentral.Models
{
    public class PaginadoResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalRows { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public string RawJson { get; set; } = string.Empty;
    }
}
