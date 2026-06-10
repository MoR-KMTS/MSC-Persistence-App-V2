using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DCS.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // Role maps to the same msc schema, but it is a separate bounded context: nothing navigates
        // to it (D-4). It is reached only by querying the Roles set by Id.
        builder.ToTable("Roles", MscSchema.Name);

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(r => r.RowVersion).IsRowVersion();

        builder.Property(r => r.Code).IsRequired().HasMaxLength(32);
        builder.HasIndex(r => r.Code).IsUnique();

        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Family).IsRequired().HasMaxLength(100);
    }
}
