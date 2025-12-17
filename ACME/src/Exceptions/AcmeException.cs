namespace ACME.Exceptions;

public abstract class AcmeException(string message) : Exception(message)
{
    public string UrnBase { get; protected set; } = "urn:ietf:params:acme:error";
    public abstract string ErrorType { get; }

    public virtual HttpModel.AcmeErrorHttp GetHttpError()
    {
        return new HttpModel.AcmeErrorHttp($"{UrnBase}:{ErrorType}", Message);
    }
}