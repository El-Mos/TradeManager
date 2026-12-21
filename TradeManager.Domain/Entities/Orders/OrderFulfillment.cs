using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Orders
{
    public class OrderFulfillment :BaseEntity
    {

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public DateTime FulfillmentDate { get; set; }

        public string? Notes { get; set; }

        public ICollection<OrderFulfillmentItem> Items { get; set; }
            = new List<OrderFulfillmentItem>();
    }
}
