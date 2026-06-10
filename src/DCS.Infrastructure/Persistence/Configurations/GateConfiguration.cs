using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DCS.Infrastructure.Persistence.Configurations;

public sealed class GateConfiguration : IEntityTypeConfiguration<Gate>
{
    public void Configure(EntityTypeBuilder<Gate> builder)
    {
        builder.ToTable("Gates", MscSchema.Name);

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(g => g.RowVersion).IsRowVersion();

        builder.Property(g => g.StageId)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(g => g.Code).IsRequired().HasMaxLength(16);
        builder.HasIndex(g => g.Code).IsUnique();

        builder.Property(g => g.Name).IsRequired().HasMaxLength(200);

        builder.Property(g => g.Primitive)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(g => g.ExitCriteria).IsRequired().HasMaxLength(500);
        builder.Property(g => g.ApproverCount).IsRequired();

        // D-4: the approving role is referenced BY VALUE only. No Role navigation / FK.
        builder.Property(g => g.ApproverRoleId)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();
    }
}
