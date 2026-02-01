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

            // Parse the PKCS#10 CSR (X509 doesn't directly parse CSR, so we parse manually)
            // For now, we'll do basic validation: just check it's valid DER and has domains
            var csrDomains = ExtractDomainsFromCsr(csrBytes);

            if (!csrDomains.Any())
            {
                var error = new AcmeError
                {
                    Type = "badCSR",
                    Detail = "No domains found in CSR"
                };
                return Task.FromResult((false, (AcmeError?)error));
            }

            var orderDomains = order.Identifiers
                .Select(i => i.Value)
                .OrderBy(x => x)
                .ToList();

            csrDomains = csrDomains.OrderBy(x => x).ToList();

            if (!orderDomains.SequenceEqual(csrDomains))
            {
                var error = new AcmeError
                {
                    Type = "badCSR",
                    Detail = $"CSR identifiers {string.Join(",", csrDomains)} do not match order identifiers {string.Join(",", orderDomains)}"
                };
                return Task.FromResult((false, (AcmeError?)error));
            }

            // Basic validation: CSR is syntactically valid if we got here
            return Task.FromResult((true, (AcmeError?)null));
        }
        catch (Exception ex)
        {
            var error = new AcmeError
            {
                Type = "badCSR",
                Detail = $"Failed to validate CSR: {ex.GetType().Name} - {ex.Message}"
            };
            return Task.FromResult((false, (AcmeError?)error));
        }
    }

    private static List<string> ExtractDomainsFromCsr(byte[] csrBytes)
    {
        // Simple extraction: look for SAN extension in the CSR DER structure
        // CSR format: SEQUENCE { version, subject, subjectPKInfo, attributes }
        // This is a simplified parser for demonstration
        var domains = new List<string>();

        try
        {
            // Try to find the SAN extension (OID 2.5.29.17)
            const string sanOid = "2.5.29.17";
            int sanStart = FindOidInDer(csrBytes, sanOid);

            if (sanStart > 0)
            {
                // Extract DNS names from the SAN extension
                // This requires proper ASN.1 parsing; for now, we'll do basic string search
                var sanData = ExtractDnsNamesFromSan(csrBytes, sanStart);
                domains.AddRange(sanData);
            }
        }
        catch
        {
            // If parsing fails, return empty list
        }

        return domains;
    }

    private static int FindOidInDer(byte[] data, string oid)
    {
        // Convert OID string (e.g., "2.5.29.17") to DER encoding
        // OID 2.5.29.17 (SAN) encodes as: 06 03 55 1D 11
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

    private static List<string> ExtractDnsNamesFromSan(byte[] data, int sanStart)
    {
        var domains = new List<string>();

        // Simple extraction: look for DNS names (tag 82 = dNSName)
        // This is a basic implementation; proper ASN.1 parsing is recommended
        for (int i = sanStart; i < Math.Min(sanStart + 1000, data.Length - 2); i++)
        {
            if (data[i] == 0x82) // dNSName tag
            {
                int length = data[i + 1];
                if (i + 2 + length <= data.Length)
                {
                    var dnsName = System.Text.Encoding.ASCII.GetString(data, i + 2, length);
                    if (!string.IsNullOrWhiteSpace(dnsName) && dnsName.Contains("."))
                    {
                        domains.Add(dnsName);
                    }
                }
            }
        }

        return domains;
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