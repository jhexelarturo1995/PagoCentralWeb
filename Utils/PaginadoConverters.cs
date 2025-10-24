using PagoCentral.Models;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PagoCentral.Utils
{
    public static class PaginadoConverters
    {
        public static PaginadoResult<T> ToPaginadoResult<T>(
        this PaginadoJsonResult src,
        JsonSerializerOptions? opts = null)
        {
            var options = opts ?? new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var items = src.Items.Deserialize<List<T>>(options) ?? new List<T>();

            return new PaginadoResult<T>
            {
                Items = items,
                TotalRows = ToInt(src.Meta, "total_rows"),
                Page = ToInt(src.Meta, "page"),
                PageSize = ToInt(src.Meta, "page_size"),
                TotalPages = ToInt(src.Meta, "total_pages"),
                RawJson = src.RawJson
            };
        }

        // Versión dinámica (sin DTOs): cada fila = Dictionary<string, object?>
        public static PaginadoResult<Dictionary<string, object?>> ToPaginadoResultDynamic(this PaginadoJsonResult src)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var items = new List<Dictionary<string, object?>>();
            foreach (var node in src.Items)
            {
                var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                if (node is JsonObject obj)
                {
                    foreach (var kv in obj)
                        dict[kv.Key] = kv.Value?.Deserialize<object>(options);
                }
                items.Add(dict);
            }

            return new PaginadoResult<Dictionary<string, object?>>
            {
                Items = items,
                TotalRows = ToInt(src.Meta, "total_rows"),
                Page = ToInt(src.Meta, "page"),
                PageSize = ToInt(src.Meta, "page_size"),
                TotalPages = ToInt(src.Meta, "total_pages"),
                RawJson = src.RawJson
            };
        }



        static int ToInt(JsonObject obj, string name)
        {
            var n = obj[name];
            if (n is null) return 0;

            // Si es JsonValue, pruebo varios tipos numéricos
            if (n is JsonValue v)
            {
                if (v.TryGetValue<int>(out var i)) return i;
                if (v.TryGetValue<long>(out var l)) return checked((int)l);
                if (v.TryGetValue<decimal>(out var d)) return (int)d;
                if (v.TryGetValue<double>(out var dbl)) return (int)Math.Round(dbl);
            }

            // Último recurso: parsear por string (invariante)
            var s = n.ToString();
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var i2)) return i2;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d2)) return (int)d2;
            return 0;
        }
    }



}
