using Newtonsoft.Json.Linq;
using PagoCentral.Models;

namespace PagoCentral.Utils
{
    public class Helpers
    {

        public static ClienteModel? ParseCliente(JToken token)
        {
            if (token == null) return null;

            if (token is JArray arr)
                return arr.FirstOrDefault()?.ToObject<ClienteModel>();

            if (token is JObject obj)
                return obj.ToObject<ClienteModel>();

            return null;
        }
    }
}
