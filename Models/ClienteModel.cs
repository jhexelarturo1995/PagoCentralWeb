namespace PagoCentral.Models
{
    public class ClienteModel : EntidadBase
    {
        public decimal? nu_id_banco { get; set; }
        public string vc_siglas_banco { get; set; }
        public string vc_desc_banco { get; set; }
        public bool? bi_estado { get; set; }


        public int? nu_id_cliente { get; set; }
        public bool? bi_sin_info { get; set; }
        public int? nu_id_tipo_doc_identidad { get; set; }
        public string vc_nro_doc_identidad { get; set; }
        public string ch_tipo_personeria { get; set; }
        public string vc_nombre { get; set; }
        public string vc_ape_paterno { get; set; }
        public string vc_ape_materno { get; set; }
        public int? nu_id_tipo_documento { get; set; }
        public string vc_email { get; set; }
        public string vc_direccion { get; set; }
        public int? nu_id_departamento { get; set; }
        public int? nu_id_provincia { get; set; }
        public int? nu_id_distrito { get; set; }
    }
}
