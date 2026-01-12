// csharp
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ACME.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ACME.Db;

public class AppDb(DbContextOptions options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Identifier> Identifiers => Set<Identifier>();
    public DbSet<Authorization> Authorizations => Set<Authorization>();
    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Nonce> Nonces => Set<Nonce>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ValueComparer for List<string> to ensure EF Core compares collection contents rather than references.
        var contactsComparer = new ValueComparer<List<string>?>(
            (c1, c2) => ReferenceEquals(c1, c2) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
            c => c == null ? 0 : c.Aggregate(0, (a, v) => a * 23 + (v == null ? 0 : v.GetHashCode())),
            c => c == null ? null : new List<string>(c)
        );

        modelBuilder
            .Entity<Account>(entity =>
            {
                entity.HasKey(a => a.AccountId);
                entity.Property(a => a.Jwk)
                    .HasConversion(new JwkValueConverter())
                    .HasColumnType("json");

                // Configure Contacts with JSON conversion and a value comparer so EF Core can detect changes by content.
                var contactsProp = entity.Property(a => a.Contacts)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v ?? new List<string>(), (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<List<string>>(v ?? "[]", (JsonSerializerOptions?)null) ?? new List<string>()
                    );
                // Attach the comparer to the property's metadata
                contactsProp.Metadata.SetValueComparer(contactsComparer);

                entity.Property(a => a.AccountId)
                    .HasColumnType("varchar(36)")
                    .IsRequired();
            });
        var converter = new ValueConverter<AcmeError?, string?>(
            v => v == null ? null : JsonSerializer.Serialize(v, new JsonSerializerOptions()),
            v => v == null ? null : JsonSerializer.Deserialize<AcmeError>(v, new JsonSerializerOptions())
        );
        modelBuilder.Entity<Order>()
            .Property(o => o.Error)
            .HasConversion(converter)
            .HasColumnType("json");
        modelBuilder.Entity<Challenge>(entity =>
        {
            entity.Property(c => c.Error)
                .HasConversion(converter)
                .HasColumnType("json");
        });
        modelBuilder.Entity<Nonce>(entity =>
        {
            entity.HasKey(n => n.Token);
        });
    }
}