using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using ACME.Model;

namespace ACME.Services;

public class DefaultCsrValidator : ICsrValidator
{
    public Task<(bool isValid, AcmeError? error)> ValidateCsrAsync(Order order, string csr, CancellationToken cancellationToken)
    {
        try
        {
            // Decode base64url CSR
            var csrBytes = DecodeBase64Url(csr);
            var request = new CertificateRequest(csrBytes);
            
            // Validate that CSR identifiers match order identifiers
            var csrDomains = request.Extensions
                .OfType<X509SubjectAlternativeNameExtension>()
                .FirstOrDefault()?
                .EnumerateDnsNames()
                .ToList() ?? new List<string>();
            
            if (!csrDomains.Any())
                csrDomains = new List<string> { request.Subject.Name };
            
            var orderDomains = order.Identifiers
                .Select(i => i.Value)
                .OrderBy(x => x)
                .ToList();
            
            csrDomains = csrDomains.OrderBy(x => x).ToList();
            
            if (!orderDomains.SequenceEqual(csrDomains))
            {
                var error = new AcmeError 
                { 
                    Type = AcmeErrorType.BadCSR,
                    Detail = "CSR identifiers do not match order identifiers"
                };
                return Task.FromResult((false, error));
            }
            
            // Validate CSR signature
            if (!request.PublicKey.Verify())
            {
                var error = new AcmeError 
                { 
                    Type = AcmeErrorType.BadSignatureAlgorithm,
                    Detail = "CSR signature is invalid"
                };
                return Task.FromResult((false, error));
            }
            
            return Task.FromResult((true, (AcmeError?)null));
        }
        catch (Exception ex)
        {
            var error = new AcmeError 
            { 
                Type = AcmeErrorType.BadCSR,
                Detail = $"Failed to validate CSR: {ex.Message}"
            };
            return Task.FromResult((false, error));
        }
    }
    
    private static byte[] DecodeBase64Url(string input)
    {
        var output = input
            .Replace('-', '+')
            .Replace('_', '/');
        
        switch (output.Length % 4)
        {
            case 2:
                output += "==";
                break;
            case 3:
                output += "=";
                break;
        }
        
        return Convert.FromBase64String(output);
    }
}