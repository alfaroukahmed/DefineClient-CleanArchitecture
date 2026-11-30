using DefineClientClean.Entities;
using DefineClientClean.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DefineClientClean.Infrastructure.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<invoice>
{
    public void Configure(EntityTypeBuilder<invoice> builder)
    {
        builder.HasKey(x => x.invoiceId);

        builder.Property(x => x.TradeValue)
            .HasPrecision(18, 2);

        builder.Property(x => x.Commission)
            .HasPrecision(18, 2);

        builder.Property(x => x.Tax)
            .HasPrecision(18, 2);

        builder.Property(x => x.Total)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.Order)
            .WithOne(x => x.Invoice)
            .HasForeignKey<invoice>(x => x.OrderId);
    }
}