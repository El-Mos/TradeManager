using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Catalog;
using TradeManager.Domain.Entities.Orders;

namespace TradeManager.Domain.Entities.Invoices
{
    public class InvoiceItem :BaseEntity
    {

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; } = null!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int ItemUnitId { get; set; }
        public ItemUnit ItemUnit { get; set; } = null!;

        public int? OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }

        public string UnitName { get; set; } = null!;

        public decimal ConversionFactor { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Discount { get; set; }
        // One time price: ignored by price suggestions
        public bool IsExceptionalPrice { get; set; }
    }
}
