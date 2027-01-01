
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeManager.Domain.Entities.Companies;

namespace TradeManager.Infrastructure.Persistence.Configurations.Companies;

public class CompanyContactPhoneConfiguration
    : IEntityTypeConfiguration<CompanyContactPhone>
{
    public void Configure(EntityTypeBuilder<CompanyContactPhone> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Label)
            .HasMaxLength(50);

        builder.Property(x => x.IsPrimary)
            .IsRequired();

        builder.HasOne(x => x.CompanyContact)
            .WithMany(x => x.Phones)
            .HasForeignKey(x => x.CompanyContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.CompanyContactId);
    }
}
