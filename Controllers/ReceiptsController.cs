using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using PagoCentral.code;
using PagoCentral.Models;
using PagoCentral.Models.Request;
using PagoCentral.Models.ViewModel;
using PagoCentral.Utils;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PagoCentral.Controllers;

public class ReceiptsController : Controller
{

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ReceiptsController> _logger;
    private static WebApiClient client = null;

    public ReceiptsController(IHttpContextAccessor httpContextAccessor, ILogger<ReceiptsController> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        client = new WebApiClient(httpContextAccessor.HttpContext.Session.GetString("jwt"));
        _logger = logger;
    }


    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Index()
    {
        HttpContext.ClearUserSession();
        HttpContext.Session.Clear();


        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return View();
    }
    [Route("Receipts/FirstTime/{phoneNumber:int?}")]
    public async Task<IActionResult> FirstTime(int? phoneNumber )
    {
        HttpContext.SetUserSession(new UserSession(
              nu_id_cliente: 0,
              vc_nro_celular: phoneNumber.ToString(),
              vc_usuario: phoneNumber.ToString(),
              ShowMenu: false,
              isUsuarioConectado: false,
              vc_correo_electronico: ""
          ));


        return View();
    }




    [HttpPost]
    public async Task<IActionResult> GetValidaComprobantePago([FromForm] ComprobantePagoRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";

            string? vc_nro_Celular = HttpContext.GetNumeroCelular();
            model.vc_nro_celular = vc_nro_Celular;
            var resultado = await client.get_valida_comprobante_pago(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });


            if (resultado.nu_tran_stdo == "1")
            {
                HttpContext.UpdateIdCliente(Convert.ToInt32(resultado.nu_tran_pkey));

            }

            return Ok(new { ok = true, resultado });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
    }

    [HttpGet("Receipts/ValidExitosa/{idCliente:int}/{showmenu:bool?}")]
    public async Task<IActionResult> ValidExitosa(int? idCliente, bool showmenu = false)
    {
        ViewBag.ShowMenu = showmenu;

        if (idCliente is not int id)
            return View();

        var cliente = await client.get_Cliente(id);
        ViewBag.IdCliente = id;
        ViewBag.Cliente = cliente;

        return View();
    }

    public IActionResult ValidError() => View();


    [HttpPost]
    public async Task<IActionResult> Search([FromForm] string phone)
    {
        try
        {
            var soloDigitos = Regex.Replace(phone ?? string.Empty, @"\D", "");

            var model = new ValidacionRequestModel
            {
                vc_nombre_conexion = "SQL",
                nu_tran_ruta = 1,
                phone_number = soloDigitos
            };

            var resultado = await client.validacion_telefono(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });

            int? idCliente = null;
            bool exists = false;
            bool showmenu = false;

            // Asumiendo que stdo "1" o "2" = cliente ya existente
            if (resultado.nu_tran_stdo == "1" || resultado.nu_tran_stdo == "2")
            {
                if (!int.TryParse(resultado.nu_tran_pkey?.ToString(), out var idParsed))
                    return StatusCode(500, new { ok = false, message = "El servicio devolvió un ID de cliente inválido." });

                idCliente = idParsed;
                exists = true;
                showmenu = (resultado.nu_tran_stdo == "2");
            }

            return Ok(new
            {
                ok = true,
                exists,
                idCliente,
                showmenu,
                resultado
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos para {Phone}", phone);
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios para {Phone}", phone);
            return StatusCode(504, new { ok = false, message = "Tiempo de espera agotado. Intenta nuevamente." });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta para {Phone}", phone);
            return StatusCode(500, new { ok = false, message = "Error de formato en la respuesta del servicio." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en Search para {Phone}", phone);
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }


    [HttpPost]
    public async Task<IActionResult> getUsuarioAgente([FromForm] UsuarioAgenteRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";
            var resultado = await client.get_usuario_agente(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });

            var showmenu = (resultado.nu_tran_stdo == "1" );

            var idCliente = model.nu_id_cliente;
            var nroCelular = model.vc_usuario ?? string.Empty;

            HttpContext.SetUserSession(new UserSession(
                nu_id_cliente: model.nu_id_cliente,
                vc_nro_celular: nroCelular,
                vc_usuario: model.vc_usuario,
                ShowMenu: resultado.nu_tran_stdo == "1",
                isUsuarioConectado: resultado.nu_tran_stdo == "1",
                vc_correo_electronico: resultado.vc_tran_codi
            ));

            return Ok(new { ok = true, resultado, showmenu });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos para {Usuario}", model?.vc_usuario);
            return StatusCode(503, new
            {
                nu_tran_stdo = "0",
                tx_tran_mnsg = "No se pudo contactar al servicio remoto. Inténtalo más tarde."
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios para  {Usuario}", model?.vc_usuario);
            return StatusCode(504, new
            {
                nu_tran_stdo = "0",
                tx_tran_mnsg = "Se agotó el tiempo de espera comunicándose con el servicio. Intenta nuevamente."
            });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta para  {Usuario}", model?.vc_usuario);
            return StatusCode(502, new
            {
                nu_tran_stdo = "0",
                tx_tran_mnsg = "La respuesta del servicio tiene un formato inválido."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en getUsuarioAgente para  {Usuario}", model?.vc_usuario);
            return StatusCode(500, new
            {
                nu_tran_stdo = "0",
                tx_tran_mnsg = "Ocurrió un error inesperado al procesar la solicitud."
            });
        }
    }


    [Route("Receipts/{idCliente:int}/List")]
    [Route("Receipts/{idCliente:int}/List/{page:int?}")]
    public async Task<IActionResult> List(int? idCliente,  int page = 1, int? phone_number = 0)
    {
        if (idCliente is not int id)
            return View();

        var cliente = await client.get_Cliente(id);
        ViewBag.IdCliente = id;
        ViewBag.Cliente = cliente;

        var model = new ComprobantePagoRequestModel
        {
            vc_nombre_conexion = "SQL",
            nu_id_cliente = id,
            page = page,
            pagesize = 10
        };

        var resultComprobantePago = await client.sel_Comprobante_Pago(model);
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        opts.Converters.Add(new NullableIntConverter());

        var pag = resultComprobantePago.ToPaginadoResult<ComprobantePagoModel>(opts);

        var vm = new ComprobantePagoViewModel
        {
            Items = pag.Items
                   .OrderByDescending(x => x.dt_fecha)   // <-- ordenada
                   .ThenByDescending(x => x.nu_nro_comp_pago)
                   .ToList(),
            TotalRows = pag.TotalRows,
            Page = pag.Page,
            PageSize = pag.PageSize,
            TotalPages = pag.TotalPages,
            IdCliente = id
        };

        return View(vm);
    }

    [Route("Receipts/SmsCheck/{phoneNumber:int?}")]
    public IActionResult SmsCheck( int phoneNumber) 
    {

        int? idCliente = HttpContext.GetIdCliente();
        string? vc_nro_Celular = HttpContext.GetNumeroCelular();
        if (idCliente is null || idCliente <= 0)
            return RedirectToAction("Index", "Receipts");



        var model = new ValidacionSmsViewModel
        {
            phone = phoneNumber.ToString(),
            IdCliente = idCliente
        };


        return View(model); 
    }


    [HttpPost]
    public IActionResult InsValidacionCode([FromForm] ValidacionSmsRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";
            model.vc_tran_usua_regi = model.vc_nro_celular;
            model.vc_correo_electronico = "jhexelarturo10@gmail.com";

            var telefono = model.vc_nro_celular; 

            _ = client.ins_validacion_telefono_sms(model)
                .ContinueWith(t =>
                {
                    _logger.LogError(t.Exception, "ins_validacion_telefono_sms falló para {Phone}", telefono);
                }, TaskContinuationOptions.OnlyOnFaulted);

            var resultado = new ProcessModel
            {
                nu_tran_stdo = "1",
                nu_tran_pkey = "",
                vc_tran_codi = "",
                tx_tran_mnsg = "",
            };
            return Ok(new { ok = true, resultado });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sincronico preparando InsValidacionCode para {Phone}", model?.vc_nro_celular);
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }



    [Route("Receipts/SmsCode/{idCliente:int}/{phoneNumber:int?}")]
    public IActionResult SmsCode(int? idCliente, int phoneNumber)
    {


        var model = new ValidacionSmsViewModel
        {
            phone = phoneNumber.ToString(),
            IdCliente = idCliente
        };


        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ValidacionCode([FromForm] ValidacionSmsRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";
            model.vc_tran_usua_regi = model.vc_nro_celular;

            var resultado = await client.get_validacion_telefono_sms(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });


            return Ok(new { ok = true, resultado });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos para {Phone}", model.phone);
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios para {Phone}", model.phone);
            return StatusCode(504, new { ok = false, message = "Tiempo de espera agotado. Intenta nuevamente." });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta para {Phone}", model.phone);
            return StatusCode(500, new { ok = false, message = "Error de formato en la respuesta del servicio." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en Search para {Phone}", model.phone);
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }


    [Route("Receipts/CreateAccount/{idCliente:int}/{phoneNumber:int?}")]
    public IActionResult CreateAccount(int? idCliente, int phoneNumber)
    {

        int? id = HttpContext.GetIdCliente();
        string? vc_nro_Celular = HttpContext.GetNumeroCelular();
        if (id is null || id <= 0)
            return RedirectToAction("Index", "Receipts");


        var model = new RegistrarUsuarioViewModel
        {
            phone = phoneNumber.ToString(),
            IdCliente = idCliente
        };


        return View(model);
    }



    [HttpPost]
    public async Task<IActionResult> InsCreateAccount([FromForm] RegistrarUsuarioRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";
            model.vc_tran_usua_regi = model.vc_nro_celular;

            var resultado = await client.registrar_usuario(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });


            if (resultado.nu_tran_stdo == "1")
            {
                HttpContext.UpdateCorreoElectronico(model.vc_correo_electronico);

            }

            return Ok(new { ok = true, resultado });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos para {Phone}", model.vc_nro_celular);
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios para {Phone}", model.vc_nro_celular);
            return StatusCode(504, new { ok = false, message = "Tiempo de espera agotado. Intenta nuevamente." });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta para {Phone}", model.vc_nro_celular);
            return StatusCode(500, new { ok = false, message = "Error de formato en la respuesta del servicio." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en Search para {Phone}", model.vc_nro_celular);
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }

    public async Task<IActionResult> EmailCode()
    {

        int? id = HttpContext.GetIdCliente();
        string? vc_correo_electronico = HttpContext.GetCorreoElectronico();
        string? vc_nro_Celular = HttpContext.GetNumeroCelular();

        if (id is null || id <= 0)
            return RedirectToAction("Index", "Receipts");


        var model = new ValidacionCorreoViewModel
        {
            nu_id_cliente = id,
            vc_nro_celular = vc_nro_Celular,
            vc_correo_electronico = vc_correo_electronico
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult InsValidacionCodeCorreoElectronico()
    {
        int? id = HttpContext.GetIdCliente();
        string? correo = HttpContext.GetCorreoElectronico();
        string? celular = HttpContext.GetNumeroCelular();

        var model = new ValidacionCorreoRequestModel
        {
            vc_nombre_conexion = "SQL",
            nu_id_cliente = id,
            vc_nro_celular = celular,
            vc_correo_electronico = correo
        };

        _ = client.validacion_correo_electronico(model)
            .ContinueWith(t =>
            {
                _logger.LogError(t.Exception, "validacion_correo_electronico falló para Cliente {Id}", id);
            }, TaskContinuationOptions.OnlyOnFaulted);

        var resultado = new ProcessModel
        {
            nu_tran_stdo = "1",
            nu_tran_pkey = "",
            vc_tran_codi = "",
            tx_tran_mnsg = "",
        };

        // Respuesta inmediata asumiendo éxito
        return Ok(new { ok = true, resultado });
    }

    [HttpPost]
    public async Task<IActionResult> ValidacionCodeCorreoElectronico([FromForm] ValidacionCorreoRequestModel model)
    {
        try
        {
            model.vc_nombre_conexion = "SQL";
            model.vc_tran_usua_regi = model.vc_nro_celular;
            string? vc_correo_electronico = HttpContext.GetCorreoElectronico();
            model.vc_correo_electronico = vc_correo_electronico;

            var resultado = await client.get_validacion_correo_electronico(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });


            if(resultado.nu_tran_stdo == "1")
            {
                HttpContext.ClearUserSession();
                HttpContext.Session.Clear();

                HttpContext.SetUserSession(new UserSession(
                    nu_id_cliente: (int)model.nu_id_cliente,
                    vc_nro_celular: model.vc_nro_celular,
                    vc_usuario: model.vc_nro_celular,
                    ShowMenu: resultado.nu_tran_stdo == "1",
                    isUsuarioConectado: resultado.nu_tran_stdo == "1",
                    vc_correo_electronico: model.vc_correo_electronico
                ));
            }

            return Ok(new { ok = true, resultado });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos para {Phone}", model.vc_nro_celular);
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios para {Phone}", model.vc_nro_celular);
            return StatusCode(504, new { ok = false, message = "Tiempo de espera agotado. Intenta nuevamente." });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta para {Phone}", model.vc_nro_celular);
            return StatusCode(500, new { ok = false, message = "Error de formato en la respuesta del servicio." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en Search para {Phone}", model.vc_nro_celular);
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }

    public async Task<IActionResult> UpdateProfile() {

        int? id = HttpContext.GetIdCliente();
        if (id is null || id <= 0)
            return RedirectToAction("Index", "Receipts");


        JToken clienteToken = await client.get_Cliente(id);

        List<TipoDocumentoModel> tipoDocumentoModelList = await client.Sel_Tipo_Documento();

        List<DepartamentoModel> depatamentoModelList = await client.Sel_Departamento();
        List<ProvinciaModel> provinciaModelList = await client.Sel_Provincia(1);
        List<DistritoModel> distritoModelList = await client.Sel_Distrito(1,1);

        // conviertes rápido al modelo con los mismos nombres:
        var cliente = Helpers.ParseCliente(clienteToken);
        var model = new UpdateClientViewModel
        {
            clienteModel = cliente,
            tipoDocumentoModelList = tipoDocumentoModelList,
            depatamentoModelList = depatamentoModelList,
            provinciaModelList = provinciaModelList,
            distritoModelList = distritoModelList
        };


        return View(model);

    }

    [HttpPost]
    public async Task<IActionResult> provinciaSel([FromForm] int? idDepartamento)
    {
        try
        {
            List<ProvinciaModel> provinciaModelList = await client.Sel_Provincia(idDepartamento);          


            return Ok(new { ok = true, provinciaModelList });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos");
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
    }


    [HttpPost]
    public async Task<IActionResult> distritoSel([FromForm] int? idDepartamento, int? idProvincia)
    {
        try
        {
            List<DistritoModel> distritoModelList = await client.Sel_Distrito(idDepartamento, idProvincia);


            return Ok(new { ok = true, distritoModelList });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos");
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
    }

    [HttpPost]
    public async Task<IActionResult> updActualizarCliente([FromForm] ClienteRequestModel model)
    {
        try
        {
            int? id = HttpContext.GetIdCliente();

            model.nu_id_cliente = (int)id;

            var resultado = await client.actualizar_cliente(model);
            if (resultado == null)
                return StatusCode(502, new { ok = false, message = "Sin respuesta del servicio de validación." });


            return Ok(new { ok = true, resultado });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Fallo HTTP llamando a servicios externos");
            return StatusCode(503, new { ok = false, message = "No se pudo contactar al servicio remoto. Intenta más tarde." });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Timeout/TaskCanceled llamando a servicios");
            return StatusCode(504, new { ok = false, message = "Tiempo de espera agotado. Intenta nuevamente." });
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "Formato inválido al procesar la respuesta ");
            return StatusCode(500, new { ok = false, message = "Error de formato en la respuesta del servicio." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en updActualizarCliente");
            return StatusCode(500, new { ok = false, message = "Ocurrió un error inesperado." });
        }
    }




}
