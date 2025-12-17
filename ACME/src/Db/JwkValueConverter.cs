using ACME.Model;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ACME.Db;

public class JwkValueConverter : ValueConverter<Jwk, string>
{
    public JwkValueConverter()
        : base(
            jwk => jwk.Json,     // cách lưu xuống DB
            json => new Jwk(json) // cách đọc lên và convert thành object
        )
    {}
}