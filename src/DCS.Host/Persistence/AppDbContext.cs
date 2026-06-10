using DCS.Domain.Entities;
using DCS.Infrastructure.Persistence;
using DCS.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DCS.Host.Persistence;

/// <summary>
/// The single concrete EF Core context (composition root). Implements <see cref="IMscDbContext"/>;
/// DI forwards the interface to this same scoped instance.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IMscDbContext
{
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<Stage> Stages => Set<Stage>();
    public DbSet<Gate> Gates => Set<Gate>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Snag> Snags => Set<Snag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all five IEntityTypeConfiguration<T> by assembly scan — never registered by hand.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkflowDefinitionConfiguration).Assembly);
    }
}
