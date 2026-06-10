using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DCS.Infrastructure.Persistence;

/// <summary>
/// Persistence seam. Consumers (handlers, seeders) depend on this interface, never on the concrete
/// <c>AppDbContext</c>. The concrete context lives in the host and is forwarded to this interface
/// via DI as the same scoped instance.
/// </summary>
public interface IMscDbContext
{
    DbSet<WorkflowDefinition> WorkflowDefinitions { get; }
    DbSet<Stage> Stages { get; }
    DbSet<Gate> Gates { get; }
    DbSet<Role> Roles { get; }
    DbSet<Snag> Snags { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
