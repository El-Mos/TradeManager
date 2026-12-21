using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Orders
{
    public class OrderFulfillmentItem :BaseEntity
    {
        public int OrderFulfillmentId { get; set; }
        public OrderFulfillment OrderFulfillment { get; set; } = null!;

        public int OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; } = null!;

        public decimal Quantity { get; set; }
    }
}
