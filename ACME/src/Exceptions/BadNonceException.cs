namespace ACME.Exceptions;

public class BadNonceException() : AcmeException(Detail)
{
    private const string Detail = "The nonce could not be accepted.";

    public override string ErrorType => "badNonce";
}