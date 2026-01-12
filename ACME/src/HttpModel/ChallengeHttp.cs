using System.Globalization;
using ACME.Model;
namespace ACME.HttpModel;
/// <summary>
/// Represents an ACME challenge
/// https://tools.ietf.org/html/rfc8555#section-7.1.5
/// </summary>
public class ChallengeHttp
{
    public ChallengeHttp(Challenge model, string challengeUrl)
    {
        if (model is null)
            throw new ArgumentNullException(nameof(model));

        if (string.IsNullOrEmpty(challengeUrl))
            throw new ArgumentNullException(nameof(challengeUrl));

        Type = model.Type;
        Token = model.Token;

        Status = EnumMappings.GetEnumString(model.Status);
        Url = challengeUrl;

        Validated = model.Validated?.ToString("o", CultureInfo.InvariantCulture);
        Error = model.Error != null ? new AcmeErrorHttp(model.Error) : null;
    }


    public string Type { get; }
    public string Token { get; }

    public string Status { get; }

    public string? Validated { get; }
    public AcmeErrorHttp? Error { get; }

    public string Url { get; }
}