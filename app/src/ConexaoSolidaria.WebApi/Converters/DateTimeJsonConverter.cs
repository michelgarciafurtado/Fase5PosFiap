using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConexaoSolidaria.WebApi.Converters;

public sealed class DateTimeJsonConverter : JsonConverter<DateTime>
{
    private const string Formato = "dd/MM/yyyy";
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if(reader.TokenType == JsonTokenType.String && DateTime.TryParseExact(
            reader.GetString(),
            Formato,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var data))
        {
            return data;
        }

        throw new JsonException("Data invalida. Utilize o formato dd/MM/yyyy.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
       writer.WriteStringValue(value.ToString(Formato, CultureInfo.InvariantCulture));
    }
}
