using ACME.Model;

namespace ACME.HttpModel.Requests;

public class CreateOrderRequest
{
    public List<IdentifierHttp>? Identifiers { get; set; }

    public DateTimeOffset? NotBefore { get; set; }
    public DateTimeOffset? NotAfter { get; set; }
}