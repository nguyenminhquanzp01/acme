using ACME.Model;

namespace ACME.Services.Abstract;

public interface IAccountService
{
    Task<Account> CreateAccountAsync(Jwk jwk, List<string>? contact,
        bool termsOfServiceAgreed, CancellationToken cancellationToken);

    Task<Account?> FindAccountAsync(Jwk jwk, CancellationToken cancellationToken);

    Task<Account?> LoadAccountAsync(string accountId, CancellationToken cancellationToken);

    Task<Account> FromRequestAsync(CancellationToken cancellationToken);
}