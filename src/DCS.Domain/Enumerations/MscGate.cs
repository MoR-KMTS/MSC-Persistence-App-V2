using DCS.Domain.Common;

namespace DCS.Domain.Enumerations;

/// <summary>
/// The six predefined MSC gates (G01–G06), each carrying its stage, primitive, exit criteria,
/// approver count and approving role.
/// </summary>
/// <remarks>
/// The numeric thresholds embedded in the exit criteria (G02 "&#8805; 10", G04 "&#8805; 3 of 5")
/// are the <i>proposed</i> defaults from the design docs and are flagged <c>pending_sec_validation</c>
/// (the FSD literal for the vote says "2 or more"). The gate→approver-role assignment is inferred
/// from the MSC actor responsibilities; the source docs do not pin it explicitly.
/// </remarks>
public sealed class MscGate : Enumeration
{
    public static readonly MscGate G01 = new(1, "MSC-G01", "Nomination Validation",
        GatePrimitive.Sequential, "Snag is genuinely Class A and not a duplicate", 1, MscStage.Stage1, MscRole.Pow4);

    public static readonly MscGate G02 = new(2, "MSC-G02", "Threshold",
        GatePrimitive.Conditional, "Candidate pool reaches the configured threshold (≥ 10)", 1, MscStage.Stage1, MscRole.Pow4);

    public static readonly MscGate G03 = new(3, "MSC-G03", "Quorum",
        GatePrimitive.NofN, "All 5 committee members present", 5, MscStage.Stage2, MscRole.Dcm);

    public static readonly MscGate G04 = new(4, "MSC-G04", "Vote",
        GatePrimitive.NofN, "Majority (≥ 3 of 5) approves", 3, MscStage.Stage2, MscRole.Dcm);

    public static readonly MscGate G05 = new(5, "MSC-G05", "Revision Submission",
        GatePrimitive.Sequential, "At least one approved snag in the package", 1, MscStage.Stage3, MscRole.Pow4);

    public static readonly MscGate G06 = new(6, "MSC-G06", "Release SLA",
        GatePrimitive.Sla, "Documentation procedure completes within the SLA ceiling", 1, MscStage.Stage3, MscRole.Pow4);

    private MscGate(
        int id,
        string code,
        string name,
        GatePrimitive primitive,
        string exitCriteria,
        int approverCount,
        MscStage stage,
        MscRole approverRole) : base(id, name)
    {
        Code = code;
        Primitive = primitive;
        ExitCriteria = exitCriteria;
        ApproverCount = approverCount;
        Stage = stage;
        ApproverRole = approverRole;
    }

    public string Code { get; }
    public GatePrimitive Primitive { get; }
    public string ExitCriteria { get; }
    public int ApproverCount { get; }
    public MscStage Stage { get; }
    public MscRole ApproverRole { get; }

    public static MscGate FromCode(string code) =>
        GetAll<MscGate>().Single(g => g.Code == code);

    public static IEnumerable<MscGate> ForStage(MscStage stage) =>
        GetAll<MscGate>().Where(g => g.Stage == stage).OrderBy(g => g.Id);
}
