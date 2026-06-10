using DCS.Domain.Common;
using DCS.Domain.Enumerations;

namespace DCS.Domain.Entities;

/// <summary>
/// A workflow actor. Treated as a <i>separate bounded context</i> (D-4): other entities reference
/// a role only by its <see cref="Entity.Id"/> value — never via a navigation property.
/// </summary>
public sealed class Role : Entity
{
    private Role() { } // EF

    private Role(string code, string name, string family)
    {
        Code = code;
        Name = name;
        Family = family;
    }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Family { get; private set; } = null!;

    public static Result<Role> Create(string code, string name, string family)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Error.Validation("Role code is required.");
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("Role name is required.");
        if (string.IsNullOrWhiteSpace(family))
            return Error.Validation("Role family is required.");

        return new Role(code.Trim(), name.Trim(), family.Trim());
    }

    /// <summary>Total constructor from the canonical catalog (used by seeding).</summary>
    public static Role FromCatalog(MscRole role) => new(role.Code, role.Name, role.Family);
}
