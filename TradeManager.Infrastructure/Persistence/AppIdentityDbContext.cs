using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TradeManager.Domain.Entities.Catalog;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Financial;
using TradeManager.Domain.Entities.Invoices;
using TradeManager.Domain.Entities.Invoices.Returns;
using TradeManager.Domain.Entities.Orders;
using TradeManager.Infrastructure.Identity;

// Add the namespaces containing your Domain entities here.

namespace TradeManager.Infrastructure.Persistence
{
    public class AppIdentityDbContext : IdentityDbContext<AppUser>
    {
        public AppIdentityDbContext(
            DbContextOptions<AppIdentityDbContext> options)
            : base(options)
        {
        }

        // Identity
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // Companies
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<CompanyAddress> CompanyAddresses => Set<CompanyAddress>();
        public DbSet<CompanyContact> CompanyContacts => Set<CompanyContact>();
        public DbSet<CompanyContactPhone> CompanyContactPhones => Set<CompanyContactPhone>();

        // Catalog
        public DbSet<ItemCategory> ItemCategories => Set<ItemCategory>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<ItemUnit> ItemUnits => Set<ItemUnit>();

        // Orders
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderFulfillment> OrderFulfillments => Set<OrderFulfillment>();
        public DbSet<OrderFulfillmentItem> OrderFulfillmentItems => Set<OrderFulfillmentItem>();

        // Invoices
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

        // Payments
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();

        // Returns
        public DbSet<Return> Returns => Set<Return>();
        public DbSet<ReturnItem> ReturnItems => Set<ReturnItem>();
        public DbSet<ReturnSettlement> ReturnSettlements => Set<ReturnSettlement>();

        // Company Credits
        public DbSet<CompanyBalanceAccount> CompanyBalanceAccounts => Set<CompanyBalanceAccount>();
        public DbSet<CompanyCreditTransaction> CompanyCreditTransactions => Set<CompanyCreditTransaction>();

        // Financial
        public DbSet<DailyJournalEntry> DailyJournalEntries
            => Set<DailyJournalEntry>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
                Assembly.GetExecutingAssembly());

            builder.Entity<OrderItem>()
                .HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId);

            builder.Entity<PaymentAllocation>()
                .HasOne(x => x.Payment)
                .WithMany(p => p.Allocations)   // ده إصلاح PaymentId1
                .HasForeignKey(x => x.PaymentId);

            builder.Entity<PaymentAllocation>()
                .HasOne(x => x.Invoice)
                .WithMany()
                .HasForeignKey(x => x.InvoiceId);


            foreach (var fk in builder.Model.GetEntityTypes()
                .Where(t => t.ClrType.Namespace!.StartsWith("TradeManager.Domain"))
                .SelectMany(t => t.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
