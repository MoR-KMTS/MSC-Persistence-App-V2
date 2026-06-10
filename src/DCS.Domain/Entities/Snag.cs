using DCS.Domain.Common;
using DCS.Domain.Enumerations;

namespace DCS.Domain.Entities;

/// <summary>
/// A snag nominated into the MSC workflow. The nominating role is held by Ulid value (D-4).
/// </summary>
public sealed class Snag : Entity
{
    private Snag() { } // EF

    private Snag(Ulid workflowDefinitionId, SnagClass snagClass, string description, SnagStatus status, Ulid nominatedByRoleId)
    {
        WorkflowDefinitionId = workflowDefinitionId;
        Class = snagClass;
        Description = description;
        Status = status;
        NominatedByRoleId = nominatedByRoleId;
    }

    public Ulid WorkflowDefinitionId { get; private set; }
    public SnagClass Class { get; private set; }
    public string Description { get; private set; } = null!;
    public SnagStatus Status { get; private set; }

    /// <summary>Cross-context reference to the nominating <see cref="Role"/> — by value only (D-4).</summary>
    public Ulid NominatedByRoleId { get; private set; }

    /// <summary>
    /// First-gate (MSC-G01) class invariant: the MSC workflow only considers Class A snags. A
    /// missing/blank description or a non-Class-A snag is an expected failure, not an exception.
    /// </summary>
    public static Result<Snag> Nominate(Ulid workflowDefinitionId, SnagClass snagClass, string description, Ulid nominatedByRoleId)
    {
        if (snagClass != SnagClass.A)
            return Error.Validation("The MSC workflow only considers Class A snags.");
        if (string.IsNullOrWhiteSpace(description))
            return Error.Validation("Snag description is required.");

        return new Snag(workflowDefinitionId, SnagClass.A, description.Trim(), SnagStatus.Identified, nominatedByRoleId);
    }
}
