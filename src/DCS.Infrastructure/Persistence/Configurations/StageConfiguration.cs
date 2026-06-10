using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DCS.Infrastructure.Persistence.Configurations;

public sealed class StageConfiguration : IEntityTypeConfiguration<Stage>
{
    public void Configure(EntityTypeBuilder<Stage> builder)
    {
        builder.ToTable("Stages", MscSchema.Name);

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(s => s.RowVersion).IsRowVersion();

        builder.Property(s => s.WorkflowDefinitionId)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(s => s.Number).IsRequired();
        builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Description).HasMaxLength(1000);

        // A workflow may not list the same stage number twice.
        builder.HasIndex(s => new { s.WorkflowDefinitionId, s.Number }).IsUnique();

        // Computed enumeration view — not persisted.
        builder.Ignore(s => s.AsEnumeration);

        builder.HasMany(s => s.Gates)
            .WithOne()
            .HasForeignKey(g => g.StageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Gates).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
