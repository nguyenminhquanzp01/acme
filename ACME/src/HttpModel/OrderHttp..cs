using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ACME.HttpModel;
using ACME.Model;
using ACME.Model.Enum;

/// <summary>
/// Represents an ACME order
/// https://tools.ietf.org/html/rfc8555#section-7.1.3
/// </summary>
public class OrderHttp
    {
        public OrderHttp(Order model,
            IEnumerable<string> authorizationUrls, string finalizeUrl, string certificateUrl)
        {
            if (model is null)
                throw new System.ArgumentNullException(nameof(model));

            if (authorizationUrls is null)
                throw new System.ArgumentNullException(nameof(authorizationUrls));

            if (string.IsNullOrEmpty(finalizeUrl))
                throw new System.ArgumentNullException(nameof(finalizeUrl));

            if (string.IsNullOrEmpty(certificateUrl))
                throw new System.ArgumentNullException(nameof(certificateUrl));

            Status = EnumMappings.GetEnumString(model.Status);
            
            Expires = model.Expires?.ToString("o", CultureInfo.InvariantCulture);
            NotBefore = model.NotBefore?.ToString("o", CultureInfo.InvariantCulture);
            NotAfter = model.NotAfter?.ToString("o", CultureInfo.InvariantCulture);

            Identifiers = model.Identifiers.Select(x => new IdentifierHttp(x)).ToList();
            Authorizations = new List<string>(authorizationUrls);

            if(model.Status == OrderStatus.Ready)
                Finalize = finalizeUrl;

            if(model.Status == OrderStatus.Valid)
                Certificate = certificateUrl;

            if(model.Error != null)
            Error = new AcmeErrorHttp(model.Error);
        }

        public string Status { get; }

        public List<IdentifierHttp> Identifiers { get; }

        public string? Expires { get; }
        public string? NotBefore { get; }
        public string? NotAfter { get; }

        public AcmeErrorHttp? Error { get; }

        public List<string> Authorizations { get; }
        
        public string? Finalize { get; }
        public string? Certificate { get; }
    }
