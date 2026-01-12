using ACME.Model;


public interface IChallengeValidator
{
    Task<(bool IsValid, AcmeError? error)> ValidateChallengeAsync(Challenge challenge, Account account, CancellationToken cancellationToken);
}
