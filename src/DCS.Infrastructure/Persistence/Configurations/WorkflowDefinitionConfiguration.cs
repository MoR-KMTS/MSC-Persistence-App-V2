using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DCS.Infrastructure.Persistence.Configurations;

public sealed class WorkflowDefinitionConfiguration : IEntityTypeConfiguration<WorkflowDefinition>
{
    public void Configure(EntityTypeBuilder<WorkflowDefinition> builder)
    {
        builder.ToTable("WorkflowDefinitions", MscSchema.Name);

        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();

        builder.Property(w => w.RowVersion).IsRowVersion();

        builder.Property(w => w.Code).IsRequired().HasMaxLength(16);
        builder.HasIndex(w => w.Code).IsUnique();

        builder.Property(w => w.Name).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Version).IsRequired();
        builder.Property(w => w.IsActive).IsRequired();

        builder.Property(w => w.CurrentStageNumber).IsRequired();
        builder.Property(w => w.CurrentGateCode).IsRequired().HasMaxLength(16);

        // Current stage/gate are rebuilt from the enumeration catalogs — not persisted columns.
        builder.Ignore(w => w.CurrentStage);
        builder.Ignore(w => w.CurrentGate);

        // Intra-schema navigations are allowed within msc (read-only collections backed by fields).
        builder.HasMany(w => w.Stages)
            .WithOne()
            .HasForeignKey(s => s.WorkflowDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(w => w.Stages).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(w => w.Snags)
            .WithOne()
            .HasForeignKey(s => s.WorkflowDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(w => w.Snags).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
