namespace PagoCentral.Models.Request
{
    public class UsuarioAgenteRequestModel : EntidadBase
    {

        public int? nu_id_cliente { get; set; }
        public string? vc_usuario { get; set; }
        public string? vc_contrasena { get; set; }        
    }
}
