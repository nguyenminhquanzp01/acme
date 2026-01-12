using ACME.Exceptions;

namespace ACME.Model;

public class AcmeError
{

    public string Type { get; set; } = null!;
    public string Detail { get; set; } = null!;
    public Identifier? Identifier { get; set; }
    public List<AcmeError>? SubErrors { get; set; }

    public AcmeError() { }
    public AcmeError(string type, string detail, Identifier? identifier = null,
        IEnumerable<AcmeError>? subErrors = null)
    {
        Type = type;

        if (!type.Contains(":"))
            Type = "urn:ietf:params:acme:error:" + type;

        Detail = detail;
        Identifier = identifier;
        SubErrors = subErrors?.ToList();
    }
}