using ACME.Db;
using ACME.Exceptions;
using ACME.Model;
using ACME.Model.Enum;
using ACME.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ACME.Services;

public class DefaultAccountService(IAcmeRequestProvider requestProvider, AppDb db) : IAccountService
{
    public async Task<Account> CreateAccountAsync(Jwk jwk, List<string>? contacts,
        bool termsOfServiceAgreed, CancellationToken cancellationToken)
    {
        var newAccount = new Account()
        {
            Jwk = jwk,
            Contacts = contacts,
            TermsOfServiceAgreed = termsOfServiceAgreed ? DateTimeOffset.UtcNow : (DateTimeOffset?)null
        };
        db.Accounts.Add(newAccount);
        await db.SaveChangesAsync(cancellationToken);
        return newAccount;
    }

    public Task<Account?> FindAccountAsync(Jwk jwk, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<Account> FromRequestAsync(CancellationToken cancellationToken)
    {
        var requestHeader = requestProvider.GetHeader();

        if (string.IsNullOrEmpty(requestHeader.Kid))
            throw new MalformedRequestException("Kid header is missing");

        //TODO: Get accountId from Kid?
        var accountId = requestHeader.GetAccountId();
        var account = await LoadAccountAsync(accountId, cancellationToken);
        ValidateAccount(account);

        return account!;
    }

    public async Task<Account?> LoadAccountAsync(string accountId, CancellationToken cancellationToken)
    {
        return await db.Accounts.Where(a => a.AccountId == accountId).FirstOrDefaultAsync(cancellationToken);
    }

    private static void ValidateAccount(Account? account)
    {
        if (account == null)
            throw new NotFoundException();

        if (account.Status != AccountStatus.Valid)
            throw new ConflictRequestException(AccountStatus.Valid, account.Status);
    }
}