using ACME.Model.Enum;

namespace ACME.Model;

public class Authorization
{
    public Identifier Identifier { get; set; }
    public Authorization() { }

    public Authorization(Order order, Identifier identifier, DateTimeOffset expires)
    {
        AuthorizationId = Guid.NewGuid().ToString();
        Challenges = new List<Challenge>();

        Order = order ?? throw new ArgumentNullException(nameof(order));
        Order.Authorizations.Add(this);

        Identifier = identifier ?? throw new ArgumentNullException(nameof(identifier));
        ExpiresAt = expires;
    }
    public void SelectChallenge(Challenge challenge)
    => Challenges.RemoveAll(c => c != challenge);

    public void ClearChallenges()
        => Challenges.Clear();

    public string AuthorizationId { get; set; } = Guid.NewGuid().ToString();
    public AuthorizationStatus Status { get; set; }

    public string IdentifierType { get; set; } = null!;
    public string IdentifierValue { get; set; } = null!;

    public DateTimeOffset ExpiresAt { get; set; }

    public string OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public List<Challenge> Challenges { get; set; } = new();
    public bool IsWildcard => Identifier.IsWildcard;
}
