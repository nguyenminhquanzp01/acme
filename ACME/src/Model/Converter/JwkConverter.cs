using System.Text.Json;
using System.Text.Json.Serialization;

namespace ACME.Model.Converter;

public class JwkConverter : JsonConverter<Jwk>
{
    public override Jwk Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var jwkJson = JsonSerializer.Deserialize<object>(ref reader).ToString();
        return new Jwk(jwkJson);
    }

    public override void Write(Utf8JsonWriter writer, Jwk value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}