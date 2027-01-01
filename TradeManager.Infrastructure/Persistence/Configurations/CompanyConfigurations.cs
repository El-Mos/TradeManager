using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeManager.Domain.Entities.Companies;

namespace TradeManager.Infrastructure.Persistence.Configurations;

public sealed class CompanyConfiguration :
    IEntityTypeConfiguration<Company>,
    IEntityTypeConfiguration<CompanyAddress>,
    IEntityTypeConfiguration<CompanyContact>,
    IEntityTypeConfiguration<CompanyContactPhone>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.TaxNumber).HasMaxLength(50);
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.TaxNumber)
            .IsUnique()
            .HasFilter("[TaxNumber] IS NOT NULL");
    }

    public void Configure(EntityTypeBuilder<CompanyAddress> builder)
    {
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.Notes).HasMaxLength(500);
    }

    public void Configure(EntityTypeBuilder<CompanyContact> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(150);
        builder.Property(x => x.JobTitle).HasMaxLength(100);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(500);
    }

    public void Configure(EntityTypeBuilder<CompanyContactPhone> builder)
    {
        builder.Property(x => x.PhoneNumber).HasMaxLength(30);
        builder.Property(x => x.Label).HasMaxLength(30);
    }
}
