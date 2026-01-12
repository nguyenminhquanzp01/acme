using System.ComponentModel.DataAnnotations.Schema;
using ACME.Exceptions;
using ACME.Model.Enum;

namespace ACME.Model;

public class Challenge
{
    public string ChallengeId { get; set; } = Guid.NewGuid().ToString();

    public string Type { get; set; } = null!;
    public string Url { get; set; } = null!;

    public ChallengeStatus Status { get; set; }

    public string Token { get; set; } = null!;
    public DateTimeOffset? Validated { get; set; }

    public AcmeError? Error { get; set; }

    public string AuthorizationId { get; set; }
    public Authorization Authorization { get; set; } = null!;

    [NotMapped]
    private static readonly Dictionary<ChallengeStatus, ChallengeStatus[]> _validStatusTransitions =
                new Dictionary<ChallengeStatus, ChallengeStatus[]>
                {
                    { ChallengeStatus.Pending, new [] { ChallengeStatus.Processing } },
                    { ChallengeStatus.Processing, new [] { ChallengeStatus.Processing, ChallengeStatus.Invalid, ChallengeStatus.Valid } }
                };
    public Challenge() { }
    public Challenge(Authorization authorization, string type)
    {
        if (!ChallengeTypes.AllTypes.Contains(type))
            throw new InvalidOperationException($"Unknown ChallengeType {type}");

        ChallengeId = Guid.NewGuid().ToString();

        Type = type;
        Token = CryptoString.NewValue();

        Authorization = authorization;
        Authorization.Challenges.Add(this);
    }
    public void SetStatus(ChallengeStatus nextStatus)
    {
        if (!_validStatusTransitions.ContainsKey(Status))
            throw new ConflictRequestException(nextStatus);
        if (!_validStatusTransitions[Status].Contains(nextStatus))
            throw new ConflictRequestException(nextStatus);

        Status = nextStatus;
    }
}

