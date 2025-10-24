using System.Text.Json.Nodes;

namespace PagoCentral.Models
{
    public class PaginadoJsonResult 
    {
        public JsonArray Items { get; set; } = [];
        public JsonObject Meta { get; set; } = [];
        public string RawJson { get; set; } = string.Empty;
    }
}
