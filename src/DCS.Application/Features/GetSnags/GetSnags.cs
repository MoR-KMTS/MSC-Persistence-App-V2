using DCS.Application.Abstractions;
using DCS.Domain.Common;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Application.Features.GetSnags;

/// <summary>
/// Lists the snags already identified for a workflow. Backs the duplicate-confirmation display
/// shown to a CTL user before they nominate a new snag.
/// </summary>
public sealed record GetSnagsQuery(string WorkflowCode = "MSC") : IRequest<Result<IReadOnlyList<SnagListItem>>>;

public sealed record SnagListItem(string Id, string Class, string Description, string Status);

public sealed class GetSnagsHandler(IMscDbContext db)
    : IRequestHandler<GetSnagsQuery, Result<IReadOnlyList<SnagListItem>>>
{
    public async Task<Result<IReadOnlyList<SnagListItem>>> Handle(GetSnagsQuery request, CancellationToken cancellationToken)
    {
        var definitionId = await db.WorkflowDefinitions
            .Where(w => w.Code == request.WorkflowCode)
            .Select(w => w.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (definitionId == default)
            return Error.NotFound($"No workflow with code '{request.WorkflowCode}'.");

        var snags = await db.Snags
            .AsNoTracking()
            .Where(s => s.WorkflowDefinitionId == definitionId)
            .OrderBy(s => s.Description)
            .Select(s => new SnagListItem(s.Id.ToString(), s.Class.ToString(), s.Description, s.Status.ToString()))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<SnagListItem>>(snags);
    }
}
