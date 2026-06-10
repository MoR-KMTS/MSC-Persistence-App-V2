using DCS.Domain.Common;
using DCS.Domain.Enumerations;

namespace DCS.Domain.Entities;

/// <summary>
/// Aggregate root for a workflow. In this application there is exactly one — the MSC singleton.
/// Its current position is stored as a stage number + gate code and rebuilt from the enumerations.
/// </summary>
public sealed class WorkflowDefinition : Entity
{
    private readonly List<Stage> _stages = [];
    private readonly List<Snag> _snags = [];

    private WorkflowDefinition() { } // EF

    private WorkflowDefinition(
        string code,
        string name,
        int version,
        bool isActive,
        int currentStageNumber,
        string currentGateCode)
    {
        Code = code;
        Name = name;
        Version = version;
        IsActive = isActive;
        CurrentStageNumber = currentStageNumber;
        CurrentGateCode = currentGateCode;
    }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int Version { get; private set; }
    public bool IsActive { get; private set; }

    public int CurrentStageNumber { get; private set; }
    public string CurrentGateCode { get; private set; } = null!;

    public IReadOnlyCollection<Stage> Stages => _stages.AsReadOnly();
    public IReadOnlyCollection<Snag> Snags => _snags.AsReadOnly();

    /// <summary>Current stage, rebuilt from the stored number via the enumeration catalog.</summary>
    public MscStage CurrentStage => MscStage.FromNumber(CurrentStageNumber);

    /// <summary>Current gate, rebuilt from the stored code via the enumeration catalog.</summary>
    public MscGate CurrentGate => MscGate.FromCode(CurrentGateCode);

    /// <summary>Generic factory used by the CreateWorkflowDefinition command.</summary>
    public static Result<WorkflowDefinition> Create(
        string code,
        string name,
        int version,
        MscStage currentStage,
        MscGate currentGate,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Error.Validation("Workflow code is required.");
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("Workflow name is required.");
        if (version < 1)
            return Error.Validation("Workflow version must be at least 1.");

        return new WorkflowDefinition(code.Trim(), name.Trim(), version, isActive, currentStage.Number, currentGate.Code);
    }

    /// <summary>
    /// Builds the complete predefined MSC workflow (3 stages, 6 gates) from the catalogs. Gates are
    /// linked to their approving role by Ulid value, resolved via <paramref name="roleIdResolver"/>.
    /// </summary>
    public static WorkflowDefinition CreateMscSingleton(Func<MscRole, Ulid> roleIdResolver)
    {
        var definition = new WorkflowDefinition(
            code: "MSC",
            name: "Maintaining Snags Class A Guide List",
            version: 1,
            isActive: true,
            currentStageNumber: MscStage.Stage1.Number,
            currentGateCode: MscGate.G01.Code);

        foreach (var stageEnum in MscStage.GetAll<MscStage>().OrderBy(s => s.Number))
        {
            var stage = Stage.FromCatalog(definition.Id, stageEnum, description: stageEnum.Name);
            foreach (var gateEnum in MscGate.ForStage(stageEnum))
                stage.AddGate(gateEnum, roleIdResolver(gateEnum.ApproverRole));

            definition._stages.Add(stage);
        }

        return definition;
    }

    /// <summary>
    /// Nominates a snag into this workflow. Enforces the first-gate domain invariant: only Class A
    /// snags are accepted (G01). Duplicate detection and CTL authorization are enforced upstream.
    /// </summary>
    public Result<Snag> NominateSnag(SnagClass snagClass, string description, Ulid nominatedByRoleId)
    {
        var result = Snag.Nominate(Id, snagClass, description, nominatedByRoleId);
        if (result.IsSuccess)
            _snags.Add(result.Value);

        return result;
    }
}
