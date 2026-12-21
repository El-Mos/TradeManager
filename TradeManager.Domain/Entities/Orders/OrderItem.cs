using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Catalog;

namespace TradeManager.Domain.Entities.Orders
{
    public class OrderItem : BaseEntity
    {

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int ItemUnitId { get; set; }
        public ItemUnit ItemUnit { get; set; } = null!;

        public string UnitName { get; set; } = null!;

        public decimal ConversionFactor { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal CancelledQuantity { get; set; }
    }
}
