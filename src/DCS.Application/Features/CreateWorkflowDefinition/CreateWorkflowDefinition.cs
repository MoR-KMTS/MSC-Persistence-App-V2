using DCS.Application.Abstractions;
using DCS.Domain.Common;
using DCS.Domain.Entities;
using DCS.Domain.Enumerations;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Application.Features.CreateWorkflowDefinition;

public sealed record CreateWorkflowDefinitionCommand(string Code, string Name, int Version)
    : IRequest<Result<WorkflowSummaryResponse>>;

public sealed record WorkflowSummaryResponse(string Id, string Code, string Name, int Version, bool IsActive);

public sealed class CreateWorkflowDefinitionHandler(IMscDbContext db)
    : IRequestHandler<CreateWorkflowDefinitionCommand, Result<WorkflowSummaryResponse>>
{
    public async Task<Result<WorkflowSummaryResponse>> Handle(CreateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        if (await db.WorkflowDefinitions.AnyAsync(w => w.Code == request.Code, cancellationToken))
            return Error.Conflict($"A workflow with code '{request.Code}' already exists.");

        // New definitions start at the first stage / first gate.
        var result = WorkflowDefinition.Create(request.Code, request.Name, request.Version, MscStage.Stage1, MscGate.G01);
        if (result.IsFailure)
            return result.Error;

        var definition = result.Value;
        db.WorkflowDefinitions.Add(definition);
        await db.SaveChangesAsync(cancellationToken);

        return new WorkflowSummaryResponse(definition.Id.ToString(), definition.Code, definition.Name, definition.Version, definition.IsActive);
    }
}
