using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Invoices.Returns;

namespace TradeManager.Infrastructure.Persistence.Configurations.CompanyBalances;

public class CompanyBalanceAccountConfiguration
    : IEntityTypeConfiguration<CompanyBalanceAccount>
{
    public void Configure(EntityTypeBuilder<CompanyBalanceAccount> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CurrentBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.LastUpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new { x.CompanyId, x.Type })
            .IsUnique();

        builder.HasOne(x => x.Company)
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}