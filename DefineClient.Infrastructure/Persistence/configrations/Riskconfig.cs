using DefineClientClean.Entities;
using DefineClientClean.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DefineClientClean.Infrastructure.Persistence.Configurations;

public class RiskConfiguration : IEntityTypeConfiguration<Risk>
{
    public void Configure(EntityTypeBuilder<Risk> builder)
    {
        builder.HasKey(r => r.RiskId);

        builder.Property(r => r.Value)
            .IsRequired()
            .HasMaxLength(20);
    }
}