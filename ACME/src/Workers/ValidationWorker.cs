using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ACME.Db;
using ACME.Model;
using ACME.Model.Enum;
using Microsoft.EntityFrameworkCore;


public class ValidationWorker : IValidationWorker
{
    private readonly AppDb _db;
    private readonly IChallengeValidatorFactory _challangeValidatorFactory;

    public ValidationWorker(AppDb db, IChallengeValidatorFactory challangeValidatorFactory)
    {
        _db = db;
        _challangeValidatorFactory = challangeValidatorFactory;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // Get all orders with pending authorizations
        var orders = await _db.Orders
            .Include(o => o.Authorizations)
            .ThenInclude(a => a.Challenges)
            .Include(o => o.Authorizations)
            .ThenInclude(a => a.Identifier)
            .Where(o => o.Status == OrderStatus.Pending &&
                        o.Authorizations.Any(a => a.Challenges.Any(c => c.Status == ChallengeStatus.Processing)))
            .ToListAsync(cancellationToken);

        var tasks = new Task[orders.Count];
        for (int i = 0; i < orders.Count; ++i)
            tasks[i] = ValidateOrder(orders[i], cancellationToken);

        await Task.WhenAll(tasks);
    }

    private async Task ValidateOrder(Order order, CancellationToken cancellationToken)
    {
        var account = await _db.Accounts.FindAsync(new object[] { order.AccountId }, cancellationToken);
        if (account == null)
        {
            order.SetStatus(OrderStatus.Invalid);
            order.Error = new AcmeError("TODO", "Account could not be located. Order will be marked invalid.");
            _db.Orders.Update(order);
            await _db.SaveChangesAsync(cancellationToken);

            return;
        }

        var pendingAuthZs = order.Authorizations.Where(a => a.Challenges.Any(c => c.Status == ChallengeStatus.Processing));

        foreach (var pendingAuthZ in pendingAuthZs)
        {
            if (pendingAuthZ.ExpiresAt <= DateTimeOffset.UtcNow)
            {
                pendingAuthZ.ClearChallenges();
                pendingAuthZ.SetStatus(AuthorizationStatus.Expired);
                continue;
            }

            var challenge = pendingAuthZ.Challenges[0];

            var validator = _challangeValidatorFactory.GetValidator(challenge);
            var (isValid, error) = await validator.ValidateChallengeAsync(challenge, account, cancellationToken);

            if (isValid)
            {
                challenge.SetStatus(ChallengeStatus.Valid);
                pendingAuthZ.SetStatus(AuthorizationStatus.Valid);
            }
            else
            {
                challenge.Error = error!;
                challenge.SetStatus(ChallengeStatus.Invalid);
                pendingAuthZ.SetStatus(AuthorizationStatus.Invalid);
            }
        }

        order.SetStatusFromAuthorizations();
        _db.Orders.Update(order);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
