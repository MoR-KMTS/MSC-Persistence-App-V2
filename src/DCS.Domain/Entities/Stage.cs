using DCS.Domain.Common;
using DCS.Domain.Enumerations;

namespace DCS.Domain.Entities;

/// <summary>
/// An ordered step within a <see cref="WorkflowDefinition"/>. Lives in the <c>msc</c> schema, so it
/// may hold intra-schema navigations to its <see cref="Gate"/> children.
/// </summary>
public sealed class Stage : Entity
{
    private readonly List<Gate> _gates = [];

    private Stage() { } // EF

    private Stage(Ulid workflowDefinitionId, int number, string name, string? description)
    {
        WorkflowDefinitionId = workflowDefinitionId;
        Number = number;
        Name = name;
        Description = description;
    }

    public Ulid WorkflowDefinitionId { get; private set; }
    public int Number { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public IReadOnlyCollection<Gate> Gates => _gates.AsReadOnly();

    /// <summary>The stage rebuilt as its enumeration value.</summary>
    public MscStage AsEnumeration => MscStage.FromNumber(Number);

    /// <summary>Total constructor from the stage catalog (used by seeding/aggregate building).</summary>
    internal static Stage FromCatalog(Ulid workflowDefinitionId, MscStage stage, string? description) =>
        new(workflowDefinitionId, stage.Number, stage.Name, description);

    /// <summary>Adds a gate from the catalog, wiring its approving role by Ulid value (D-4).</summary>
    internal Gate AddGate(MscGate gate, Ulid approverRoleId)
    {
        var created = Gate.FromCatalog(Id, gate, approverRoleId);
        _gates.Add(created);
        return created;
    }
}
