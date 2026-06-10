using DCS.Domain.Common;
using DCS.Domain.Enumerations;

namespace DCS.Domain.Entities;

/// <summary>
/// A decision/approval checkpoint within a <see cref="Stage"/>. Its approver role is held as a
/// bare <see cref="Ulid"/> (D-4) — there is no <c>Role</c> navigation.
/// </summary>
public sealed class Gate : Entity
{
    private Gate() { } // EF

    private Gate(
        Ulid stageId,
        string code,
        string name,
        GatePrimitive primitive,
        string exitCriteria,
        int approverCount,
        Ulid approverRoleId)
    {
        StageId = stageId;
        Code = code;
        Name = name;
        Primitive = primitive;
        ExitCriteria = exitCriteria;
        ApproverCount = approverCount;
        ApproverRoleId = approverRoleId;
    }

    public Ulid StageId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public GatePrimitive Primitive { get; private set; }
    public string ExitCriteria { get; private set; } = null!;
    public int ApproverCount { get; private set; }

    /// <summary>Cross-context reference to the approving <see cref="Role"/> — by value only (D-4).</summary>
    public Ulid ApproverRoleId { get; private set; }

    /// <summary>Total constructor from the gate catalog (used by seeding/aggregate building).</summary>
    internal static Gate FromCatalog(Ulid stageId, MscGate gate, Ulid approverRoleId) =>
        new(stageId, gate.Code, gate.Name, gate.Primitive, gate.ExitCriteria, gate.ApproverCount, approverRoleId);
}
