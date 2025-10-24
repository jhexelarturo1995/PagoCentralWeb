using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PagoCentral.Models;
using PagoCentral.Models.Request;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PagoCentral.code
{
    public class WebApiClient
    {
       /* private static readonly string url = Environment.GetEnvironmentVariable("UrlApiGlobal");

        private HttpClient client = new HttpClient();
        public WebApiClient(string jwt)
        {
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
             client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", jwt);
        }*/

        private static readonly string url = Environment.GetEnvironmentVariable("UrlApiGlobal");
        private readonly HttpClient client = new HttpClient();

        public WebApiClient(string jwt = null)
        {
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<IEnumerable<BancoModel>> Sel_Banco(BancoModel model)
        {
            IEnumerable<BancoModel> modelo = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Banco/sel_banco", model);
            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<IEnumerable<BancoModel>>();
            }
            return modelo;
        }

        public async Task<ProcessModel> validacion_telefono(ValidacionRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Validacion/validacion_telefono", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }

        public async Task<JToken> get_Cliente(int? idCLient)
        {
            JToken modelo = null;

            HttpResponseMessage response = await client.GetAsync($"api/Cliente/get/{idCLient}");

            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<JToken>();
            }

            return modelo;
        }

        public async Task<PaginadoJsonResult> sel_Comprobante_Pago(ComprobantePagoRequestModel model)
        {
            var resp = await client.PostAsJsonAsync("api/ComprobantePago/sel_Comprobante_Pago", model);
            var raw = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode) throw new HttpRequestException($"HTTP {(int)resp.StatusCode}: {raw}");

            var root = JsonNode.Parse(raw) as JsonArray ?? throw new InvalidOperationException("Se esperaba [items[], meta{}]");
            var items = root[0] as JsonArray ?? throw new InvalidOperationException("root[0] items[]");
            var meta = root[1] as JsonObject ?? throw new InvalidOperationException("root[1] meta{}");

            return new PaginadoJsonResult { Items = items, Meta = meta, RawJson = raw };
        }

        public async Task<ProcessModel> ins_validacion_telefono_sms(ValidacionSmsRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Validacion/ins_validacion_telefono_sms", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }

        public async Task<ProcessModel> get_validacion_telefono_sms(ValidacionSmsRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Validacion/get_validacion_telefono_sms", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }

        public async Task<ProcessModel> registrar_usuario(RegistrarUsuarioRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Usuario/usp_ins_usuario_agente", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }



        public async Task<ProcessModel> get_usuario_agente(UsuarioAgenteRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Usuario/get_usuario_agente", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }

        public async Task<List<TipoDocumentoModel>> Sel_Tipo_Documento()
        {
            List<TipoDocumentoModel> modelo = null;
            HttpResponseMessage response = await client.GetAsync("api/IdentityDocumentType/sel");
            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<List<TipoDocumentoModel>>();
            }
            return modelo;
        }

        public async Task<List<DepartamentoModel>> Sel_Departamento()
        {
            List<DepartamentoModel> modelo = null;
            HttpResponseMessage response = await client.GetAsync("api/Department/sel");
            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<List<DepartamentoModel>>();
            }
            return modelo;
        }

        public async Task<List<ProvinciaModel>> Sel_Provincia(int? idDepartamento)
        {
            List<ProvinciaModel> modelo = null;
            HttpResponseMessage response = await client.GetAsync($"api/Province/sel?department_id={idDepartamento}");
            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<List<ProvinciaModel>>();
            }
            return modelo;
        }

        public async Task<List<DistritoModel>> Sel_Distrito(int? idDepartamento, int? idProvincia)
        {
            List<DistritoModel> modelo = null;
            HttpResponseMessage response = await client.GetAsync($"api/District/sel?department_id={idDepartamento}&province_id={idProvincia}");
            if (response.IsSuccessStatusCode)
            {
                modelo = await response.Content.ReadAsAsync<List<DistritoModel>>();
            }
            return modelo;
        }

        public async Task<ProcessModel> actualizar_cliente(ClienteRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Cliente", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }

        public async Task<ProcessModel> validacion_correo_electronico(ValidacionCorreoRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Validacion/validacion_correo_electronico", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }



        public async Task<ProcessModel> get_validacion_correo_electronico(ValidacionCorreoRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/Validacion/get_validacion_correo_electronico", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }



        public async Task<ProcessModel> get_valida_comprobante_pago(ComprobantePagoRequestModel model)
        {

            ProcessModel m = null;
            HttpResponseMessage response = await client.PostAsJsonAsync("api/ComprobantePago/get_valida_comprobante_pago", model);
            if (response.IsSuccessStatusCode)
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            else
            {
                m = await response.Content.ReadAsAsync<ProcessModel>();
            }
            return m;
        }
    }
}
