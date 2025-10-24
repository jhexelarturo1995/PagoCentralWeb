namespace PagoCentral.Models.ViewModel
{
    public class UpdateClientViewModel
    {
        public ClienteModel clienteModel { get; set; } = new();
        public List<TipoDocumentoModel> tipoDocumentoModelList { get; set; } = new();
        public List<DepartamentoModel> depatamentoModelList { get; set; } = new();
        public List<ProvinciaModel> provinciaModelList { get; set; } = new();
        public List<DistritoModel> distritoModelList { get; set; } = new();

    }

}
