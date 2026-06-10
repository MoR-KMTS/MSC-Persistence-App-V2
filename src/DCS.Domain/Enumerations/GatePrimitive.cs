namespace DCS.Domain.Enumerations;

/// <summary>The workflow-engine primitive that types a gate's decision logic.</summary>
public enum GatePrimitive
{
    Sequential = 1,
    Conditional = 2,
    NofN = 3,
    Sla = 4
}
