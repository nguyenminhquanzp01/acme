using ACME.Model.Enum;

namespace ACME.Model;

public class Authorization
{
    public string AuthorizationId { get; set; } = Guid.NewGuid().ToString();
    public AuthorizationStatus Status { get; set; }

    public string IdentifierType { get; set; } = null!;
    public string IdentifierValue { get; set; } = null!;

    public DateTimeOffset ExpiresAt { get; set; }

    public string OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public List<Challenge> Challenges { get; set; } = new();
}
