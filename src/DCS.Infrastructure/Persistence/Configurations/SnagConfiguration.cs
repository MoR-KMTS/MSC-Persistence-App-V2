using DCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DCS.Infrastructure.Persistence.Configurations;

public sealed class SnagConfiguration : IEntityTypeConfiguration<Snag>
{
    public void Configure(EntityTypeBuilder<Snag> builder)
    {
        builder.ToTable("Snags", MscSchema.Name);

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

        builder.Property(s => s.Class)
            .HasConversion<string>()
            .HasMaxLength(1)
            .IsRequired();

        builder.Property(s => s.Description).IsRequired().HasMaxLength(1000);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        // D-4: nominating role referenced BY VALUE only. No Role navigation / FK.
        builder.Property(s => s.NominatedByRoleId)
            .HasConversion<UlidToStringConverter>()
            .HasMaxLength(UlidToStringConverter.UlidStringLength)
            .IsRequired();
    }
}
