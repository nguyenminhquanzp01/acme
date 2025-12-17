using ACME.Model;

namespace ACME.HttpModel;

public class AcmeErrorHttp
{
    public AcmeErrorHttp(Model.AcmeError model)
    {
        if (model is null)
            throw new System.ArgumentNullException(nameof(model));

        Type = model.Type;
        Detail = model.Detail;

        if (model.Identifier != null)
        {
            Identifier = new IdentifierHttp(model.Identifier);
        }

        Subproblems = model.SubErrors?
            .Select(x => new AcmeErrorHttp(x))
            .ToList();
    }

    public AcmeErrorHttp(string type, string detail)
    {
        Type = type;
        Detail = detail;
    }

    public string Type { get; set; }
    public string Detail { get; set; }
        
    public List<AcmeErrorHttp>? Subproblems { get; set; }
    public IdentifierHttp? Identifier { get; set; }
}