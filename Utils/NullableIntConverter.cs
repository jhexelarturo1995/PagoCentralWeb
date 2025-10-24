using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PagoCentral.Utils
{
    public class NullableIntConverter : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // null
            if (reader.TokenType == JsonTokenType.Null) return null;

            // número (int, long, decimal, double)
            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetInt32(out var i)) return i;
                if (reader.TryGetInt64(out var l)) return checked((int)l);
                if (reader.TryGetDecimal(out var d)) return (int)d;
                if (reader.TryGetDouble(out var db)) return (int)Math.Truncate(db);
                return null;
            }

            // string: "15", "15.0", "", "  "
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString();
                if (string.IsNullOrWhiteSpace(s)) return null;

                if (int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var i2)) return i2;
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d2)) return (int)d2;
                if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var db2)) return (int)Math.Truncate(db2);
                return null;
            }

         
            return null;
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }



}
