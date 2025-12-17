namespace ACME.HttpModel.Requests;

public class AcmePayload<TPayload>(TPayload value)
{
    public TPayload Value { get; } = value;
}