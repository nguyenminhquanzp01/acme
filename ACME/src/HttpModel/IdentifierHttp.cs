using ACME.Model;

namespace ACME.HttpModel;

/// <summary>
/// Defines an identifier as used in orders or authorizations
/// </summary>
public class IdentifierHttp
{
    public IdentifierHttp(Identifier model)
    {
        if (model is null)
            throw new System.ArgumentNullException(nameof(model));

        Type = model.Type;
        Value = model.Value;
    }

    public string Type { get; }
    public string Value { get; }
}