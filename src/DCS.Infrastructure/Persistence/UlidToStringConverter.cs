using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DCS.Infrastructure.Persistence;

/// <summary>
/// Stores a <see cref="Ulid"/> as its 26-character canonical string (mapped to <c>nvarchar(26)</c>).
/// </summary>
public sealed class UlidToStringConverter : ValueConverter<Ulid, string>
{
    public const int UlidStringLength = 26;

    public UlidToStringConverter()
        : base(id => id.ToString(), value => Ulid.Parse(value))
    {
    }
}
