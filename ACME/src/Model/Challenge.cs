using ACME.Model.Enum;

namespace ACME.Model;

public class Challenge
{
    public string ChallengeId { get; set; } = Guid.NewGuid().ToString();

    public string Type { get; set; } = null!;
    public string Url { get; set; } = null!;

    public ChallengeStatus Status { get; set; }

    public string Token { get; set; } = null!;
    public DateTimeOffset? ValidatedAt { get; set; }

    public string? ErrorJson { get; set; }

    public string AuthorizationId { get; set; }
    public Authorization Authorization { get; set; } = null!;
}

