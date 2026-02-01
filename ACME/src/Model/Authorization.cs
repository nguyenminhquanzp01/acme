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
    public void SetStatus(AuthorizationStatus nextStatus)
    {
        if (!_validStatusTransitions.ContainsKey(Status))
            throw new InvalidOperationException($"Cannot do challenge status transition from '{Status}'.");

        if (!_validStatusTransitions[Status].Contains(nextStatus))
            throw new InvalidOperationException($"Cannot do challenge status transition from '{Status}' to {nextStatus}.");

        Status = nextStatus;
    }
    private static readonly Dictionary<AuthorizationStatus, AuthorizationStatus[]> _validStatusTransitions =
            new Dictionary<AuthorizationStatus, AuthorizationStatus[]>
            {
                { AuthorizationStatus.Pending, new [] { AuthorizationStatus.Invalid, AuthorizationStatus.Expired, AuthorizationStatus.Valid } },
                { AuthorizationStatus.Valid, new [] { AuthorizationStatus.Revoked, AuthorizationStatus.Deactivated, AuthorizationStatus.Expired } }
            };

    public string AuthorizationId { get; set; } = Guid.NewGuid().ToString();
    public AuthorizationStatus Status { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public string OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public string IdentifierId { get; set; }
    public List<Challenge> Challenges { get; set; } = new();
    public bool IsWildcard => Identifier.IsWildcard;
}
