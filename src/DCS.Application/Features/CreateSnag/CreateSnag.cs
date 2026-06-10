using DCS.Application.Abstractions;
using DCS.Domain.Common;
using DCS.Domain.Entities;
using DCS.Domain.Enumerations;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Application.Features.CreateSnag;

/// <summary>
/// Nominates a snag into the MSC workflow. Encodes the first-gate (MSC-G01) intake rules:
/// CTL-only, class must be supplied, only Class A is accepted, and no duplicates.
/// </summary>
public sealed record CreateSnagCommand(string ActingRoleCode, SnagClass? Class, string? Description, string WorkflowCode = "MSC")
    : IRequest<Result<SnagResponse>>;

public sealed record SnagResponse(string Id, string Class, string Description, string Status, string NominatedByRoleId);

public sealed class CreateSnagHandler(IMscDbContext db)
    : IRequestHandler<CreateSnagCommand, Result<SnagResponse>>
{
    public async Task<Result<SnagResponse>> Handle(CreateSnagCommand request, CancellationToken cancellationToken)
    {
        // 1. Authorization — only CTL may nominate snags.
        var actingRole = MscRole.FromCode(request.ActingRoleCode);
        if (actingRole is null)
            return Error.Forbidden($"Unknown role '{request.ActingRoleCode}'.");
        if (actingRole != MscRole.Ctl)
            return Error.Forbidden("Only CTL (CSD Team Leader) users may nominate new snags.");

        // 2. G01 class presence — if no class supplied, prompt for it again.
        if (request.Class is null)
            return Error.Validation("Please input the snag class (A or B).");

        // 3. The singleton workflow aggregate (tracked, so the new snag is persisted via its collection).
        var definition = await db.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.Code == request.WorkflowCode, cancellationToken);
        if (definition is null)
            return Error.NotFound($"No workflow with code '{request.WorkflowCode}'.");

        // 4. Resolve the CTL role's identity (cross-context reference, by value only — D-4).
        var ctlRoleId = await db.Roles
            .Where(r => r.Code == MscRole.Ctl.Code)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (ctlRoleId == default)
            return Error.Conflict("The CTL role has not been seeded.");

        // 5. G01 duplicate check (SQL Server's default collation compares case-insensitively).
        var description = request.Description?.Trim() ?? string.Empty;
        var isDuplicate = await db.Snags.AnyAsync(
            s => s.WorkflowDefinitionId == definition.Id && s.Description == description,
            cancellationToken);
        if (isDuplicate)
            return Error.Conflict("This snag already exists in the workflow and will not be added again.");

        // 6. G01 class invariant lives in the domain: only Class A passes.
        var result = definition.NominateSnag(request.Class.Value, request.Description ?? string.Empty, ctlRoleId);
        if (result.IsFailure)
            return result.Error;

        await db.SaveChangesAsync(cancellationToken);

        var snag = result.Value;
        return new SnagResponse(snag.Id.ToString(), snag.Class.ToString(), snag.Description, snag.Status.ToString(), snag.NominatedByRoleId.ToString());
    }
}
