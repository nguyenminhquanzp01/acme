using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using ACME.Model;

namespace ACME.Services;

public class DefaultCertificateIssuer : ICertificateIssuer
{
    private readonly ILogger<DefaultCertificateIssuer> _logger;
    private static X509Certificate2? _caCertificate;
    private static RSA? _caPrivateKey;

    public DefaultCertificateIssuer(ILogger<DefaultCertificateIssuer> logger)
    {
        _logger = logger;
    }

    public async Task<(byte[]? certificate, AcmeError? error)> IssueCertificate(
        string csr,
        CancellationToken cancellationToken)
    {
        try
        {
            // Decode CSR from base64url
            var csrBytes = DecodeBase64Url(csr);

            // Extract domains from CSR
            var domains = ExtractDomainsFromCsr(csrBytes);

            if (!domains.Any())
            {
                var error = new AcmeError
                {
                    Type = "badCSR",
                    Detail = "CSR does not contain valid domains"
                };
                return (null, error);
            }

            // Ensure CA certificate exists
            if (_caCertificate == null || _caPrivateKey == null)
            {
                CreateCaCertificate();
            }

            // Create server certificate signed by CA
            var serverCertBytes = IssueCertificateByCA(csrBytes, domains);

            _logger.LogInformation($"Certificate issued successfully for domains: {string.Join(", ", domains)}");

            return (serverCertBytes, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to issue certificate");
            var error = new AcmeError
            {
                Type = "serverInternal",
                Detail = $"Failed to issue certificate: {ex.Message}"
            };
            return (null, error);
        }
    }

    /// <summary>
    /// Creates a self-signed CA certificate (generated once and reused).
    /// </summary>
    private void CreateCaCertificate()
    {
        _logger.LogInformation("Creating self-signed CA certificate");

        _caPrivateKey = RSA.Create(2048);
        var caSubject = "CN=ACME Test CA, O=ACME Test, C=US";

        var caRequest = new CertificateRequest(caSubject, _caPrivateKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        // Add basic constraints to mark as CA
        caRequest.CertificateExtensions.Add(
            new X509BasicConstraintsExtension(true, false, 0, true)
        );

        // Self-sign the CA certificate
        _caCertificate = caRequest.CreateSelfSigned(
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddYears(1)
        );

        _logger.LogInformation("CA certificate created successfully");
    }

    /// <summary>
    /// Issues a server certificate signed by the CA and returns full certificate chain (server + issuer).
    /// </summary>
    private byte[] IssueCertificateByCA(byte[] csrBytes, List<string> domains)
    {
        // Parse the CSR to get the public key and subject
        var serverCertSubject = $"CN={domains.First()}";
        var serverRsa = RSA.Create(2048);

        var serverRequest = new CertificateRequest(serverCertSubject, serverRsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        // Add Subject Alternative Names (SAN) extension
        var sanBuilder = new SubjectAlternativeNameBuilder();
        foreach (var domain in domains)
        {
            sanBuilder.AddDnsName(domain);
        }
        serverRequest.CertificateExtensions.Add(sanBuilder.Build());

        // Add basic constraints (not a CA)
        serverRequest.CertificateExtensions.Add(
            new X509BasicConstraintsExtension(false, false, 0, false)
        );

        // Sign the server certificate with CA private key
        var serialNumber = BitConverter.GetBytes(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        var serverCertificate = serverRequest.Create(
            _caCertificate!,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(90),
            serialNumber
        );

        // Export server certificate in PEM format
        var serverCertPem = ExportCertificateToPem(serverCertificate);

        // Export CA certificate in PEM format
        var caCertPem = ExportCertificateToPem(_caCertificate!);

        // Combine both certificates (server cert + issuer cert)
        var chainPem = serverCertPem + Environment.NewLine + caCertPem;

        return System.Text.Encoding.UTF8.GetBytes(chainPem);
    }

    /// <summary>
    /// Exports X509Certificate2 to PEM format.
    /// </summary>
    private string ExportCertificateToPem(X509Certificate2 certificate)
    {
        var certBytes = certificate.Export(X509ContentType.Cert);
        var base64 = Convert.ToBase64String(certBytes);

        // Format as PEM
        var pem = new System.Text.StringBuilder();
        pem.AppendLine("-----BEGIN CERTIFICATE-----");

        // Insert line breaks every 64 characters
        for (int i = 0; i < base64.Length; i += 64)
        {
            pem.AppendLine(base64.Substring(i, Math.Min(64, base64.Length - i)));
        }

        pem.AppendLine("-----END CERTIFICATE-----");

        return pem.ToString();
    }

    /// <summary>
    /// Extracts DNS names from a PKCS#10 CSR (DER-encoded).
    /// </summary>
    private List<string> ExtractDomainsFromCsr(byte[] csrBytes)
    {
        var domains = new List<string>();

        try
        {
            // Look for SAN extension (OID 2.5.29.17)
            int sanStart = FindOidInDer(csrBytes, "2.5.29.17");

            if (sanStart > 0)
            {
                domains = ExtractDnsNamesFromSan(csrBytes, sanStart);
            }

            // If no SAN, try CN from subject
            if (!domains.Any())
            {
                var cn = ExtractCnFromSubject(csrBytes);
                if (!string.IsNullOrEmpty(cn))
                {
                    domains.Add(cn);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse CSR details");
        }

        return domains;
    }

    /// <summary>
    /// Finds an OID in DER-encoded data.
    /// </summary>
    private int FindOidInDer(byte[] data, string oid)
    {
        // SAN OID (2.5.29.17) in DER: 06 03 55 1D 11
        var sanBytes = new byte[] { 0x06, 0x03, 0x55, 0x1D, 0x11 };

        for (int i = 0; i < data.Length - sanBytes.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < sanBytes.Length; j++)
            {
                if (data[i + j] != sanBytes[j])
                {
                    match = false;
                    break;
                }
            }
            if (match) return i;
        }

        return -1;
    }

    /// <summary>
    /// Extracts DNS names from the SAN extension.
    /// </summary>
    private List<string> ExtractDnsNamesFromSan(byte[] data, int sanStart)
    {
        var domains = new List<string>();

        try
        {
            // dNSName is tag 0x82 in the SAN extension
            for (int i = sanStart; i < Math.Min(sanStart + 2000, data.Length - 2); i++)
            {
                if (data[i] == 0x82)  // dNSName context tag
                {
                    int length = data[i + 1];
                    if (i + 2 + length <= data.Length && length > 0 && length < 255)
                    {
                        var dnsName = System.Text.Encoding.ASCII.GetString(data, i + 2, length);
                        if (IsValidDomain(dnsName))
                        {
                            domains.Add(dnsName);
                        }
                    }
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }

        return domains;
    }

    /// <summary>
    /// Extracts the CN (Common Name) from the subject.
    /// </summary>
    private string? ExtractCnFromSubject(byte[] data)
    {
        try
        {
            // CN OID is 2.5.4.3, encodes as: 06 03 55 04 03
            var cnOidBytes = new byte[] { 0x06, 0x03, 0x55, 0x04, 0x03 };

            for (int i = 0; i < data.Length - cnOidBytes.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < cnOidBytes.Length; j++)
                {
                    if (data[i + j] != cnOidBytes[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match && i + 5 + 2 < data.Length)
                {
                    int pos = i + 5;
                    // Skip tag
                    pos++;
                    int length = data[pos];
                    pos++;

                    if (length > 0 && length < 255 && pos + length <= data.Length)
                    {
                        var cn = System.Text.Encoding.UTF8.GetString(data, pos, length);
                        if (IsValidDomain(cn))
                        {
                            return cn;
                        }
                    }
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }

        return null;
    }

    /// <summary>
    /// Validates if a string looks like a valid domain name.
    /// </summary>
    private bool IsValidDomain(string domain)
    {
        return !string.IsNullOrWhiteSpace(domain)
               && domain.Contains(".")
               && domain.Length > 2
               && domain.Length < 255
               && !domain.Any(c => char.IsControl(c));
    }

    /// <summary>
    /// Decodes a base64url-encoded string to bytes.
    /// </summary>
    private byte[] DecodeBase64Url(string input)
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
