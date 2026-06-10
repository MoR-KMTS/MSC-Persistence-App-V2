using DCS.Domain.Common;

namespace DCS.Domain.Enumerations;

/// <summary>
/// Canonical catalog of the MSC actors. Modelled as a smart enum because the role codes
/// ("POW-4", "System (DCS)") are not valid C# identifiers.
/// </summary>
public sealed class MscRole : Enumeration
{
    public static readonly MscRole Ctl =
        new(1, "CTL", "CSD Team Leader", "CSD execution / engineering");

    public static readonly MscRole Pow4 =
        new(2, "POW-4", "Process Owner (Maintaining Snags Class A Guide List)", "Process owners");

    public static readonly MscRole Dcm =
        new(3, "DCM", "Divisional Committee Members", "CSD leadership / management");

    public static readonly MscRole Dma =
        new(4, "DMA", "CSD Division Manager", "CSD leadership / management");

    public static readonly MscRole SystemDcs =
        new(5, "System (DCS)", "Platform actor", "platform / not a human family");

    private MscRole(int id, string code, string name, string family) : base(id, name)
    {
        Code = code;
        Family = family;
    }

    public string Code { get; }
    public string Family { get; }

    public static MscRole? FromCode(string? code) =>
        GetAll<MscRole>().SingleOrDefault(r => string.Equals(r.Code, code, StringComparison.OrdinalIgnoreCase));
}
