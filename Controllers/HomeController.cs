using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PagoCentral.code;
using PagoCentral.Models;

namespace PagoCentral.Controllers;

public class HomeController : Controller
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<HomeController> _logger;
    private static WebApiClient client = null;

    public HomeController(IHttpContextAccessor httpContextAccessor, ILogger<HomeController> logger)
    {
        _httpContextAccessor = httpContextAccessor; 
        client = new WebApiClient(httpContextAccessor.HttpContext.Session.GetString("jwt"));
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        /*var filtro = new BancoModel { vc_nombre_conexion = "SQL", nu_tran_ruta = 1 };
        var bancos = await client.Sel_Banco(filtro);*/
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // Limpia sesión
        HttpContext.Session.Clear();

        // Cierra la cookie de autenticación
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // ?? Pide al navegador limpiar cache/cookies/storage del sitio (Chromium/Firefox soportan)
        Response.Headers["Clear-Site-Data"] = "\"cache\", \"cookies\", \"storage\"";

        // También marcamos no-cache en la respuesta de logout
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        // Devuelve 204: el cliente hará location.replace(...)
        return NoContent();
    }
}
