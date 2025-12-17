using System.Text.Json.Serialization;
using ACME.Model;
using ACME.Model.Converter;

namespace ACME.HttpModel.Requests;

public class AcmeHeader
{
    public string? Nonce { get; set; }
    public string? Url { get; set; }

    public string? Alg { get; set; }
    public string? Kid { get; set; }
    
    [JsonConverter(typeof(JwkConverter))]
    public Jwk? Jwk { get; set; }

    public string GetAccountId()
    {
        if (Kid == null)
            throw new InvalidOperationException();

        return Kid.Split('/').Last();
    }
}