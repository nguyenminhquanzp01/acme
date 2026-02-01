using ACME.Model.Enum;

namespace ACME.Model;

public class Order
{
    public string OrderId { get; set; } = Guid.NewGuid().ToString();
    public OrderStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? Expires { get; set; }
    public DateTimeOffset? NotBefore { get; set; }
    public DateTimeOffset? NotAfter { get; set; }
    public AcmeError? Error { get; set; }
    public byte[]? Certificate { get; set; }

    public List<Identifier> Identifiers { get; set; } = [];
    public List<Authorization> Authorizations { get; set; } = [];
    public string? CertificateSigningRequest { get; set; }

    public string AccountId { get; set; }
    public Account Account { get; set; } = null!;
    private static readonly Dictionary<OrderStatus, OrderStatus[]> _validStatusTransitions =
            new Dictionary<OrderStatus, OrderStatus[]>
            {
                { OrderStatus.Pending, new [] { OrderStatus.Ready, OrderStatus.Invalid } },
                { OrderStatus.Ready, new [] { OrderStatus.Processing, OrderStatus.Invalid } },
                { OrderStatus.Processing, new [] { OrderStatus.Valid, OrderStatus.Invalid } },
            };
    public void SetStatus(OrderStatus nextStatus)
    {
        if (!_validStatusTransitions.ContainsKey(Status))
            throw new InvalidOperationException($"Cannot do challenge status transition from '{Status}'.");

        if (!_validStatusTransitions[Status].Contains(nextStatus))
            throw new InvalidOperationException($"Cannot do challenge status transition from '{Status}' to {nextStatus}.");

        Status = nextStatus;
    }

    public void SetStatusFromAuthorizations()
    {
        if (Authorizations.All(a => a.Status == AuthorizationStatus.Valid))
            SetStatus(OrderStatus.Ready);

        if (Authorizations.Any(a => a.Status.IsInvalid()))
            SetStatus(OrderStatus.Invalid);
    }
}