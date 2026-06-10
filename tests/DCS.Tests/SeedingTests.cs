using DCS.Host.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Tests;

/// <summary>Verifies the singleton seed and its idempotency, and exercises read/write of the graph.</summary>
public sealed class SeedingTests : IAsyncLifetime
{
    private const string ConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=MscSeedTest;Trusted_Connection=True;TrustServerCertificate=True";

    private static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = NewContext();
        await context.Database.EnsureDeletedAsync();
    }

    [Fact]
    public async Task Seeding_creates_singleton_with_3_stages_6_gates_and_5_roles()
    {
        await using (var context = NewContext())
            await MscSeeder.SeedAsync(context);

        await using var verify = NewContext();
        var definition = await verify.WorkflowDefinitions
            .Include(w => w.Stages)
            .ThenInclude(s => s.Gates)
            .SingleAsync(w => w.Code == "MSC");

        Assert.Equal(3, definition.Stages.Count);
        Assert.Equal(6, definition.Stages.Sum(s => s.Gates.Count));
        Assert.Equal(5, await verify.Roles.CountAsync());
        Assert.True(definition.IsActive);
        Assert.Equal(1, definition.CurrentStageNumber);
        Assert.Equal("MSC-G01", definition.CurrentGateCode);
    }

    [Fact]
    public async Task Seeding_is_idempotent()
    {
        await using (var context = NewContext())
            await MscSeeder.SeedAsync(context);
        await using (var context = NewContext())
            await MscSeeder.SeedAsync(context);

        await using var verify = NewContext();
        Assert.Equal(1, await verify.WorkflowDefinitions.CountAsync());
        Assert.Equal(3, await verify.Stages.CountAsync());
        Assert.Equal(6, await verify.Gates.CountAsync());
        Assert.Equal(5, await verify.Roles.CountAsync());
    }
}
