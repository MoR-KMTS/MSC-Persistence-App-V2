using DCS.Domain.Entities;
using DCS.Host.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Tests;

/// <summary>
/// Model-build assertions. These inspect the EF model only — no database connection is made.
/// </summary>
public sealed class ModelTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            // A connection string is required to build the SQL Server model, but it is never opened.
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MscModelOnly;TrustServerCertificate=True")
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void Every_entity_maps_to_the_msc_schema()
    {
        using var context = CreateContext();
        Assert.All(context.Model.GetEntityTypes(), entity => Assert.Equal("msc", entity.GetSchema()));
    }

    [Fact]
    public void Every_entity_has_a_RowVersion_concurrency_token()
    {
        using var context = CreateContext();
        foreach (var entity in context.Model.GetEntityTypes())
        {
            var rowVersion = entity.FindProperty("RowVersion");
            Assert.NotNull(rowVersion);
            Assert.True(rowVersion!.IsConcurrencyToken, $"{entity.ClrType.Name}.RowVersion must be a concurrency token.");
        }
    }

    [Fact]
    public void No_entity_declares_a_Role_navigation()
    {
        using var context = CreateContext();
        foreach (var entity in context.Model.GetEntityTypes())
        {
            Assert.DoesNotContain(
                entity.GetNavigations(),
                nav => nav.TargetEntityType.ClrType == typeof(Role));
        }
    }

    [Fact]
    public void All_primary_keys_are_Ulid_stored_as_nvarchar_26()
    {
        using var context = CreateContext();
        foreach (var entity in context.Model.GetEntityTypes())
        {
            var key = entity.FindPrimaryKey()!.Properties.Single();
            Assert.Equal(typeof(Ulid), key.ClrType);            // no Guid / int keys
            Assert.Equal(26, key.GetMaxLength());               // nvarchar(26)
        }
    }
}
