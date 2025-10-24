namespace PagoCentral.Models
{
    public class ComprobantePagoModel 
    {
        public int? nu_id_comp_pago { get; set; }
        public int? nu_id_sms { get; set; }
        public int? nu_id_tipo_documento { get; set; }
        public string? vc_nro_celular { get; set; }
        public string? vc_nro_serie { get; set; }
        public int? nu_nro_comp_pago { get; set; }
        public DateTime? dt_fecha { get; set; }
        public int? nu_id_cliente { get; set; }
        public int? nu_id_tipo_doc_identidad { get; set; }
        public string? vc_nro_doc_identidad { get; set; }
        public string? ch_tipo_personeria { get; set; }
        public string? vc_nombre { get; set; }
        public string? vc_ape_paterno { get; set; }
        public string? vc_ape_materno { get; set; }
        public string? vc_razon_social { get; set; }
        public string? vc_email { get; set; }
        public string? vc_direccion { get; set; }
        public int? nu_id_departamento { get; set; }
        public int? nu_id_provincia { get; set; }
        public int? nu_id_distrito { get; set; }
        public int? nu_id_producto { get; set; }
        public decimal? nu_importe_total { get; set; }
        public bool? bi_emitido_fe { get; set; }
        public DateTime? dt_fec_reg { get; set; }
        public bool? bi_estado { get; set; }
    }
}
