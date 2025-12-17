namespace ACME.Exceptions;

public class BadSignatureAlgorithmException() : AcmeException(Detail)
{
    private const string Detail = "The ALG is not supported.";

    public override string ErrorType => "badSignatureAlgorithm";
}
