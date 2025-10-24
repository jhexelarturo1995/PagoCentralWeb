using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PagoCentral.Utils
{
    // Datos “globales por sesión” que quieres tener disponibles
    public record UserSession(
        int? nu_id_cliente, 
        string vc_nro_celular, 
        string vc_usuario, 
        bool ShowMenu, 
        bool isUsuarioConectado, 
        string vc_correo_electronico
        );

    public static class UserSessionExtensions
    {
        private const string Key = "user.session";

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // Guarda todo el objeto tipado en Session
        public static void SetUserSession(this HttpContext ctx, UserSession value)
            => ctx.Session.SetString(Key, JsonSerializer.Serialize(value, JsonOpts));

        // Obtiene el objeto completo (o null si no existe)
        public static UserSession? GetUserSession(this HttpContext ctx)
        {
            var json = ctx.Session.GetString(Key);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<UserSession>(json, JsonOpts);
        }

        // Borra la sesión del usuario (solo este bloque)
        public static void ClearUserSession(this HttpContext ctx)
            => ctx.Session.Remove(Key);


        public static void UpdateIdCliente(this HttpContext ctx, int? nuevoId)
        {
            var ses = ctx.GetUserSession();
            var actualizada = (ses is null)
                ? new UserSession(nuevoId, "", "", false, false, "")
                : ses with { nu_id_cliente = nuevoId };

            ctx.SetUserSession(actualizada);
        }

        public static void UpdateCorreoElectronico(this HttpContext ctx, string correoNuevo)
        {
            var ses = ctx.GetUserSession()
                      ?? throw new InvalidOperationException("No existe UserSession en la sesión.");
            ctx.SetUserSession(ses with { vc_correo_electronico = correoNuevo?.Trim() ?? "" });
        }

        // Helpers de acceso rápido (opcionales)
        public static int? GetIdCliente(this HttpContext ctx) => ctx.GetUserSession()?.nu_id_cliente;
        public static string? GetDescUsuario(this HttpContext ctx) => ctx.GetUserSession()?.vc_usuario;
        public static string? GetNumeroCelular(this HttpContext ctx) => ctx.GetUserSession()?.vc_nro_celular;
        public static bool GetShowMenu(this HttpContext ctx) => ctx.GetUserSession()?.ShowMenu ?? false;
        public static bool GetUsuarioConectado(this HttpContext ctx) => ctx.GetUserSession()?.isUsuarioConectado ?? false;
        public static string? GetCorreoElectronico(this HttpContext ctx) => ctx.GetUserSession()?.vc_correo_electronico;
    }
}
