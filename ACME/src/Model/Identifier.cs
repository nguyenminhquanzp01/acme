namespace ACME.Model;

public class Identifier
{
    public string IdentifierId { get; set; }= Guid.NewGuid().ToString();

    public string Type { get; set; } = null!; // "dns"
    public string Value { get; set; } = null!; // example.com

    public string OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public bool IsWildcard => Value.StartsWith("*");
}
