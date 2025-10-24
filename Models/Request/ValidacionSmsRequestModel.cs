namespace PagoCentral.Models.Request
{
    public class ValidacionSmsRequestModel : EntidadBase
    {

        public string code { get; set; }
        public string idCliente { get; set; }
        public string phone { get; set; }

        public decimal? nu_id_cliente { get; set; }
        public string? vc_nro_celular { get; set; }
        public string? vc_cod_validacion { get; set; }
        public string? vc_correo_electronico { get; set; }
    }
}
