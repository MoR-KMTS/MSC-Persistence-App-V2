using DCS.Domain.Common;

namespace DCS.Domain.Enumerations;

/// <summary>
/// The three predefined MSC stages. The <see cref="Enumeration.Id"/> is the stage number, so the
/// workflow's current stage can be rebuilt from a stored number via <see cref="FromNumber"/>.
/// </summary>
public sealed class MscStage : Enumeration
{
    public static readonly MscStage Stage1 = new(1, "Collecting and Reviewing New Class A Snags");
    public static readonly MscStage Stage2 = new(2, "Committee Meeting and Voting");
    public static readonly MscStage Stage3 = new(3, "Guide List Revision and Release");

    private MscStage(int number, string name) : base(number, name) { }

    public int Number => Id;

    public static MscStage FromNumber(int number) =>
        GetAll<MscStage>().Single(s => s.Number == number);
}
