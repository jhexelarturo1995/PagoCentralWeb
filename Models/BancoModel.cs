namespace PagoCentral.Models
{
    public class BancoModel: EntidadBase
    {
        public decimal? nu_id_banco { get; set; }
        public string vc_siglas_banco { get; set; }
        public string vc_desc_banco { get; set; }
        public bool? bi_estado { get; set; }
    }
}
