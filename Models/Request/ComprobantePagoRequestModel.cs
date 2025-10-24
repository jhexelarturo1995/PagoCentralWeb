namespace PagoCentral.Models.Request
{
    public class ComprobantePagoRequestModel: EntidadBase
    {
        public decimal? nu_id_cliente { get; set; }
        public decimal? page { get; set; }
        public decimal? pagesize { get; set; }


        public string? vc_nro_celular { get; set; }
        public string? fecha_comprobante { get; set; }
        public string? nu_id_operador { get; set; }
        public string? nu_importe_comprobante { get; set; }
    }
}
