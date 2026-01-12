using ACME.Model;
public interface ICertificateIssuer
{
    Task<(byte[]? certificate, AcmeError? error)> IssueCertificate(string csr, CancellationToken cancellationToken);
}