using System.Globalization;
using ACME.HttpModel;
using ACME.Model;

public class AuthorizationHttp
{
    public AuthorizationHttp(Authorization model, IEnumerable<ChallengeHttp> challenges)
    {
        if (model is null)
            throw new System.ArgumentNullException(nameof(model));

        if (challenges is null)
            throw new System.ArgumentNullException(nameof(challenges));

        Status = EnumMappings.GetEnumString(model.Status);

        Expires = model.ExpiresAt.ToString("o", CultureInfo.InvariantCulture);
        Wildcard = model.IsWildcard;

        Identifier = new IdentifierHttp(model.Identifier);
        Challenges = new List<ChallengeHttp>(challenges);
    }

    public string Status { get; }

    public IdentifierHttp Identifier { get; }
    public string? Expires { get; }
    public bool? Wildcard { get; }

    public IEnumerable<ChallengeHttp> Challenges { get; }
}