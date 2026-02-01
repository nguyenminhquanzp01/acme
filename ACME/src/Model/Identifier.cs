using System.Text.Json.Serialization;

namespace ACME.Model;

public class Identifier
{
    public string IdentifierId { get; set; }= Guid.NewGuid().ToString();

    public string Type { get; set; } = null!; // "dns"
    public string Value { get; set; } = null!; // example.com
    [JsonIgnore]
    public Authorization Authorization { get; set; }
    public string OrderId { get; set; }
    public bool IsWildcard => Value.StartsWith("*");
}
