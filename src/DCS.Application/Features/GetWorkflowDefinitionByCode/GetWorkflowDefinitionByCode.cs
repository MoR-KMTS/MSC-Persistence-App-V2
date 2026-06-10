using DCS.Application.Abstractions;
using DCS.Domain.Common;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DCS.Application.Features.GetWorkflowDefinitionByCode;

public sealed record GetWorkflowDefinitionByCodeQuery(string Code) : IRequest<Result<WorkflowDetailResponse>>;

public sealed record WorkflowDetailResponse(
    string Id,
    string Code,
    string Name,
    int Version,
    bool IsActive,
    int CurrentStageNumber,
    string CurrentStageName,
    string CurrentGateCode,
    string CurrentGateName,
    IReadOnlyList<StageResponse> Stages);

public sealed record StageResponse(int Number, string Name, string? Description, IReadOnlyList<GateResponse> Gates);

public sealed record GateResponse(
    string Code,
    string Name,
    string Primitive,
    string ExitCriteria,
    int ApproverCount,
    string ApproverRoleId);

public sealed class GetWorkflowDefinitionByCodeHandler(IMscDbContext db)
    : IRequestHandler<GetWorkflowDefinitionByCodeQuery, Result<WorkflowDetailResponse>>
{
    public async Task<Result<WorkflowDetailResponse>> Handle(GetWorkflowDefinitionByCodeQuery request, CancellationToken cancellationToken)
    {
        var definition = await db.WorkflowDefinitions
            .AsNoTracking()
            .Include(w => w.Stages)
            .ThenInclude(s => s.Gates)
            .FirstOrDefaultAsync(w => w.Code == request.Code, cancellationToken);

        if (definition is null)
            return Error.NotFound($"No workflow with code '{request.Code}'.");

        var stages = definition.Stages
            .OrderBy(s => s.Number)
            .Select(s => new StageResponse(
                s.Number,
                s.Name,
                s.Description,
                s.Gates
                    .OrderBy(g => g.Code)
                    .Select(g => new GateResponse(
                        g.Code,
                        g.Name,
                        g.Primitive.ToString(),
                        g.ExitCriteria,
                        g.ApproverCount,
                        g.ApproverRoleId.ToString()))
                    .ToList()))
            .ToList();

        return new WorkflowDetailResponse(
            definition.Id.ToString(),
            definition.Code,
            definition.Name,
            definition.Version,
            definition.IsActive,
            definition.CurrentStageNumber,
            definition.CurrentStage.Name,
            definition.CurrentGateCode,
            definition.CurrentGate.Name,
            stages);
    }
}
