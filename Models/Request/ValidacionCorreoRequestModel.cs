namespace PagoCentral.Models.Request
{
    public class ValidacionCorreoRequestModel : EntidadBase
    {       

        public decimal? nu_id_cliente { get; set; }
        public string? vc_nro_celular { get; set; }
        public string? vc_correo_electronico { get; set; }
        public string? vc_cod_validacion { get; set; }
    }
}
