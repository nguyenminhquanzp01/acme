namespace ACME.Model;

public class Order
{
    public string OrderId { get; set; } = Guid.NewGuid().ToString();
    public string Status { get; set; } = null!;
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset Expires { get; set; }
    public DateTimeOffset NotBefore { get; set; }
    public DateTimeOffset NotAfter { get; set; }
    public AcmeError? Error { get; set; }
    
    public string Finalize { get; set; } = null!;
    public string? Certificate { get; set; }
    
    public List<Identifier> Identifiers { get; set; } = null!;
    public List<Authorization> Authorizations { get; set; } = null!;
    
    
    public string AccountId { get; set; }
    public Account Account { get; set; } = null!;
}