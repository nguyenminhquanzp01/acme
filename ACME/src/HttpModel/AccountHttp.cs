using ACME.Model;

namespace ACME.HttpModel;

/// <summary>
/// Represents the data of an ACME account
/// https://tools.ietf.org/html/rfc8555#section-7.1.2
/// </summary>
public class AccountHttp
{
    public AccountHttp(Account model, string ordersUrl)
    {
        if (model is null)
            throw new System.ArgumentNullException(nameof(model));

        Status = EnumMappings.GetEnumString(model.Status);

        Contact = model.Contacts;
        TermsOfServiceAgreed = model.TermsOfServiceAgreed.HasValue;

        ExternalAccountBinding = null;
        Orders = ordersUrl;
    }

    public string Status { get; set; }
    public string? Orders { get; set; }

    public List<string>? Contact { get; set; }
    public bool? TermsOfServiceAgreed { get; set; }

    public object? ExternalAccountBinding { get; set; }
}