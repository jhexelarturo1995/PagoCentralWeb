namespace PagoCentral.Models.ViewModel
{
    public class ComprobantePagoViewModel
    {
        public List<ComprobantePagoModel> Items { get; set; } = new();

        
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRows { get; set; }
        public int TotalPages { get; set; }
        public int? IdCliente { get; set; }

        // Derivados (la vista ya no calcula)
        public int Start => TotalRows == 0 ? 0 : (Page - 1) * PageSize + 1;
        public int End => TotalRows == 0 ? 0 : Math.Min(Page * PageSize, TotalRows);

        // Ventana de páginas (ajusta Window si quieres)
        public int Window { get; set; } = 7;
        public int First
        {
            get
            {
                var first = Math.Max(1, Page - Window / 2);
                var last = Math.Min(TotalPages, first + Window - 1);
                return Math.Max(1, last - Window + 1);
            }
        }
        public int Last
        {
            get
            {
                var first = First;
                return Math.Min(TotalPages, first + Window - 1);
            }
        }
    }

}
