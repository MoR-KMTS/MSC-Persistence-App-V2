namespace DCS.Domain.Enumerations;

/// <summary>
/// Snag severity classification. A Class A snag prevents energization; a Class B snag allows
/// conditional energization. The MSC workflow only governs Class A.
/// </summary>
public enum SnagClass
{
    A = 1,
    B = 2
}
