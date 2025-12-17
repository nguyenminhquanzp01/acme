using ACME.Model;

namespace ACME.Services.Abstract;

public interface INonceService
{
    Task<Nonce> CreateNonceAsync(CancellationToken cancellationToken);
    Task<bool> TryRemoveNonceAsync(Nonce nonce, CancellationToken cancellationToken);
}