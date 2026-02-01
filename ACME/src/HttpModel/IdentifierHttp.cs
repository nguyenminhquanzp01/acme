using ACME.Model;
using System.Text.Json.Serialization;

namespace ACME.HttpModel;

/// <summary>
/// Defines an identifier as used in orders or authorizations
/// </summary>
public class IdentifierHttp
{
    /// <summary>
    /// Constructor for JSON deserialization. Parameter names must match property names.
    /// </summary>
    [JsonConstructor]
    public IdentifierHttp(string type, string value)
    {
        Type = type ?? throw new System.ArgumentNullException(nameof(type));
        Value = value ?? throw new System.ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Constructor for creating from domain model.
    /// </summary>
    public IdentifierHttp(Identifier model) : this(model.Type, model.Value)
    {
        if (model is null)
            throw new System.ArgumentNullException(nameof(model));
    }

    public string Type { get; }
    public string Value { get; }
}