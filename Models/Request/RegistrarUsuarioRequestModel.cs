namespace PagoCentral.Models.Request
{
    public class RegistrarUsuarioRequestModel : EntidadBase
    {

        public decimal? nu_id_cliente { get; set; }
        public string? vc_nro_celular { get; set; }
        public string? vc_contrasena { get; set; }        
        public string? vc_correo_electronico { get; set; }
        public string? vc_primera_contraseña { get; set; }
        public string? vc_segunda_contraseña { get; set; }
    }
}
