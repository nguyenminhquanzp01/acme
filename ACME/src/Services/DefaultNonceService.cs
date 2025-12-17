using ACME.Db;
using ACME.Model;
using ACME.Services.Abstract;

namespace ACME.Services;

public class DefaultNonceService(AppDb db, ILogger<DefaultNonceService> logger)
    : INonceService
{

    public  async Task<Nonce> CreateNonceAsync(CancellationToken cancellationToken)
    {
        var nonce = new Nonce(Guid.NewGuid().ToString());
        db.Nonces.Add(nonce);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation($"Created and saved new nonce: {nonce.Token}.");

        return nonce;
    }
    

    public Task<bool> TryRemoveNonceAsync(Nonce nonce, CancellationToken cancellationToken)
    {
        var existingNonce = db.Nonces.Find(nonce.Token);
        if (existingNonce is null)
        {
            logger.LogWarning($"Nonce not found: {nonce.Token}.");
            return Task.FromResult(false);
        }

        db.Nonces.Remove(existingNonce);
        db.SaveChangesAsync(cancellationToken);
        logger.LogInformation($"Removed nonce: {nonce.Token}.");

        return Task.FromResult(true);
    }
}