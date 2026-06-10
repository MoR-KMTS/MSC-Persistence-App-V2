using System.Reflection;

namespace DCS.Domain.Common;

/// <summary>
/// DDD "smart enum" base. Unlike a C# <c>enum</c>, instances can carry behaviour and several
/// attributes, and their codes may contain characters illegal in identifiers (e.g. "MSC-G01",
/// "POW-4", "System (DCS)"). The MSC stage / gate / role catalogs derive from this.
/// </summary>
public abstract class Enumeration : IComparable
{
    protected Enumeration(int id, string name) => (Id, Name) = (id, name);

    public int Id { get; }
    public string Name { get; }

    public override string ToString() => Name;

    public static IEnumerable<T> GetAll<T>() where T : Enumeration =>
        typeof(T)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(f => f.GetValue(null))
            .Cast<T>();

    public override bool Equals(object? obj) =>
        obj is Enumeration other && GetType() == other.GetType() && Id == other.Id;

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public int CompareTo(object? other) => Id.CompareTo(((Enumeration)other!).Id);
}
