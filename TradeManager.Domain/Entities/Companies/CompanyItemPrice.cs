using TradeManager.Domain.Entities.Catalog;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Domain.Entities.Companies
{
    public class CompanyItemPrice : BaseEntity
    {
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public int ItemUnitId { get; set; }
        public ItemUnit ItemUnit { get; set; } = null!;
        // Selling and purchase prices are kept apart
        public InvoiceType Type { get; set; }
        public decimal Price { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }
}
