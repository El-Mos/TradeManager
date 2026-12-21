using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Enums;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Domain.Entities.Orders
{
    public class Order:BaseEntity
    {

        public string OrderNumber { get; set; } = null!;

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public int? CompanyContactId { get; set; }
        public CompanyContact? CompanyContact { get; set; }

        public OrderType Type { get; set; }
        public PreparationStatus preparationStatus { get; set; }
        public FulfillmentStatus fulfillmentStatus { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? ExpectedDate { get; set; }

        public string? Notes { get; set; }

        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();
    }
}
