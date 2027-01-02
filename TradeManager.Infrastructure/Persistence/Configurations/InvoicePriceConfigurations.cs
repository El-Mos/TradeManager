using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Invoices;
using TradeManager.Domain.Entities.Orders;

namespace TradeManager.Infrastructure.Persistence.Configurations;

public sealed class InvoicePriceConfiguration :
    IEntityTypeConfiguration<Invoice>,
    IEntityTypeConfiguration<CompanyItemPrice>,
    IEntityTypeConfiguration<DeliveryReversal>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.Property(x => x.InvoiceNumber).HasMaxLength(40);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.CreatedByName).HasMaxLength(200);
        builder.HasIndex(x => x.InvoiceNumber).IsUnique();
        builder.HasIndex(x => new { x.CompanyId, x.Type, x.Status, x.InvoiceDate });
        builder.HasIndex(x => x.ReviewedAtUtc);
    }

    public void Configure(EntityTypeBuilder<CompanyItemPrice> builder)
    {
        builder.ToTable("CompanyItemPrices");
        builder.HasIndex(x => new { x.CompanyId, x.ItemUnitId, x.Type }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<DeliveryReversal> builder)
    {
        builder.ToTable("DeliveryReversals");
        builder.Property(x => x.Details).HasMaxLength(4000);
        builder.Property(x => x.ReversedByName).HasMaxLength(200);
    }
}
