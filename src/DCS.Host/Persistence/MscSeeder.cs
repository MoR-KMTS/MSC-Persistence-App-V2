using DCS.Domain.Entities;
using DCS.Domain.Enumerations;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Host.Persistence;

/// <summary>
/// Idempotently seeds the singleton MSC workflow (3 stages, 6 gates) and the 5 roles. A restart
/// finds the existing workflow and does nothing.
/// </summary>
public static class MscSeeder
{
    public static async Task SeedAsync(IMscDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.WorkflowDefinitions.AnyAsync(w => w.Code == "MSC", cancellationToken))
            return;

        // Roles first (separate bounded context). Keyed by catalog entry so gates can resolve Ids.
        var roles = MscRole.GetAll<MscRole>().ToDictionary(r => r, Role.FromCatalog);
        foreach (var role in roles.Values)
            db.Roles.Add(role);

        // Build the MSC singleton; gates reference their approver role by Ulid value only (D-4).
        var definition = WorkflowDefinition.CreateMscSingleton(roleEnum => roles[roleEnum].Id);
        db.WorkflowDefinitions.Add(definition);

        await db.SaveChangesAsync(cancellationToken);
    }
}
