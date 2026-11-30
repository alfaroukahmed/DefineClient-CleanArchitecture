using DefineClientClean.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DefineClientClean.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(c => c.ClientId);

        builder.Property(c => c.ClientId)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.Email)
            .IsUnique();

        builder.Property(c => c.Balance)
           .HasPrecision(18, 2);

        builder.HasOne(c => c.Risk)
            .WithMany(r => r.Clients)
            .HasForeignKey(c => c.RiskId);

        builder.Property(c => c.NationalId)
            .IsRequired()
            .HasMaxLength(14);

        builder.HasIndex(c => c.NationalId)
            .IsUnique();

        builder.Property(c => c.isactive)
            .HasDefaultValue(false);

        builder.Property(c => c.Password)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Role)
            .IsRequired()
            .HasMaxLength(10);
    }
}