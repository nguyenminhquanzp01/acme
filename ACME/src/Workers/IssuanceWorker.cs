using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ACME.Db;
using ACME.Model;
using ACME.Model.Enum;
using Microsoft.EntityFrameworkCore;

public class IssuanceWorker : IIssuanceWorker
{
    private readonly AppDb _db;
    private readonly ICertificateIssuer _issuer;

    public IssuanceWorker(AppDb db, ICertificateIssuer issuer)
    {
        _db = db;
        _issuer = issuer;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // Get all orders that are ready for finalization (status = Processing with valid authorizations)
        var orders = await _db.Orders
            .Include(o => o.Authorizations)
            .ThenInclude(a => a.Challenges)
            .Where(o => o.Status == OrderStatus.Processing &&
                        o.CertificateSigningRequest != null &&
                        o.Authorizations.All(a => a.Status == AuthorizationStatus.Valid))
            .ToListAsync(cancellationToken);

        var tasks = new Task[orders.Count];
        for (int i = 0; i < orders.Count; ++i)
            tasks[i] = IssueCertificate(orders[i], cancellationToken);

        await Task.WhenAll(tasks);
    }

    private async Task IssueCertificate(Order order, CancellationToken cancellationToken)
    {
        var (certificate, error) = await _issuer.IssueCertificate(order.CertificateSigningRequest!, cancellationToken);

        if (certificate == null)
        {
            order.SetStatus(OrderStatus.Invalid);
            order.Error = error;
        }
        else if (certificate != null)
        {
            order.Certificate = certificate;
            order.SetStatus(OrderStatus.Valid);
        }

        _db.Orders.Update(order);
        await _db.SaveChangesAsync(cancellationToken);
    }
}