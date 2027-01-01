using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeManager.Domain.Entities.Catalog;
using TradeManager.Domain.Entities.Invoices;
using TradeManager.Domain.Entities.Orders;

namespace TradeManager.Infrastructure.Persistence.Configurations;

public sealed class CatalogOrderConfiguration :
    IEntityTypeConfiguration<ItemCategory>,
    IEntityTypeConfiguration<Item>,
    IEntityTypeConfiguration<ItemUnit>,
    IEntityTypeConfiguration<Order>,
    IEntityTypeConfiguration<OrderItem>,
    IEntityTypeConfiguration<OrderFulfillmentItem>,
    IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(30);
        builder.Property(x => x.Name).HasMaxLength(150);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<ItemUnit> builder)
    {
        builder.Property(x => x.UnitName).HasMaxLength(50);
        builder.Property(x => x.ConversionFactor).HasPrecision(18, 6);
        builder.HasIndex(x => new { x.ItemId, x.UnitName }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(x => x.OrderNumber).HasMaxLength(40);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasIndex(x => x.OrderNumber).IsUnique();
        builder.HasIndex(x => x.OrderDate);
    }

    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(x => x.UnitName).HasMaxLength(50);
        builder.Property(x => x.ConversionFactor).HasPrecision(18, 6);
        builder.Property(x => x.Quantity).HasPrecision(18, 3);
        builder.Property(x => x.CancelledQuantity).HasPrecision(18, 3);
    }

    public void Configure(EntityTypeBuilder<OrderFulfillmentItem> builder) =>
        builder.Property(x => x.Quantity).HasPrecision(18, 3);

    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        builder.Property(x => x.ConversionFactor).HasPrecision(18, 6);
        builder.Property(x => x.Quantity).HasPrecision(18, 3);
    }
}
