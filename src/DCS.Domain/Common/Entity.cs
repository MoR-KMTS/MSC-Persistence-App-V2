namespace DCS.Domain.Common;

/// <summary>
/// Base class every persisted entity derives from. Supplies the Ulid identity and the
/// optimistic-concurrency token required across the system.
/// </summary>
public abstract class Entity
{
    public Ulid Id { get; init; } = Ulid.NewUlid();

    /// <summary>Optimistic-concurrency token (SQL Server <c>rowversion</c>).</summary>
    public byte[] RowVersion { get; init; } = [];
}
