using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ACME.Model.Converter;
using ACME.Model.Enum;

namespace ACME.Model;

public class Account
{
    public string AccountId { get; set; } = Guid.NewGuid().ToString();
    public AccountStatus Status { get; set; }
    
    [JsonConverter(typeof(JwkConverter))]
    public Jwk Jwk { get; set; } = null!;
    
    [Column(TypeName = "json")]
    public List<string>? Contacts { get; set; } = new();
    public DateTimeOffset? TermsOfServiceAgreed { get; set; }
    public List<Order> Orders { get; set; } = null!;
}