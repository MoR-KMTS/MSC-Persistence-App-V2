using DCS.Domain.Entities;
using DCS.Domain.Enumerations;
using DCS.Host.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Tests;

/// <summary>Proves the RowVersion concurrency token rejects a stale update.</summary>
public sealed class ConcurrencyTests : IAsyncLifetime
{
    private const string ConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=MscConcurrencyTest;Trusted_Connection=True;TrustServerCertificate=True";

    private static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        context.Roles.Add(Role.FromCatalog(MscRole.Ctl));
        await context.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task Stale_RowVersion_throws_DbUpdateConcurrencyException()
    {
        await using var first = NewContext();
        await using var second = NewContext();

        // Both contexts load the same row (same RowVersion).
        var fromFirst = await first.Roles.FirstAsync();
        var fromSecond = await second.Roles.FirstAsync();

        // First writer wins — this bumps the row's RowVersion in the database.
        first.Entry(fromFirst).Property(nameof(Role.Name)).CurrentValue = "Updated by first";
        await first.SaveChangesAsync();

        // Second writer now holds a stale RowVersion.
        second.Entry(fromSecond).Property(nameof(Role.Name)).CurrentValue = "Updated by second";
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
    }
}
