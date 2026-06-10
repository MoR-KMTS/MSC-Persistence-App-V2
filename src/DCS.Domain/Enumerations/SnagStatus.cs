namespace DCS.Domain.Enumerations;

/// <summary>
/// Lifecycle status of a nominated snag. Within the scope of this application a snag that passes
/// the first gate is <see cref="Identified"/> — accepted into the candidate pool.
/// </summary>
public enum SnagStatus
{
    Identified = 1
}
