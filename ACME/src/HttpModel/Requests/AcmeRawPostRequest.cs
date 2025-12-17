using System.Text.Json.Serialization;
using ACME.Exceptions;

namespace ACME.HttpModel.Requests;

public class AcmeRawPostRequest
{
    private string? _header;
    private string? _signature;

    public AcmeRawPostRequest() { }

    [JsonPropertyName("protected")]
    public string Header { 
        get => _header ?? throw new NotInitializedException();
        set => _header = value;
    }
        
    [JsonPropertyName("payload")]
    public string? Payload { get; set; } 
        
    [JsonPropertyName("signature")]
    public string Signature { 
        get => _signature ?? throw new NotInitializedException();
        set => _signature = value;
    }
}