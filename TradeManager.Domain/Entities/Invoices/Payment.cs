using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Orders;
using TradeManager.Domain.Enums;

namespace TradeManager.Domain.Entities.Invoices
{
    public class Payment:BaseEntity
    {

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        // Optional: Link payment to an order
        public int? OrderId { get; set; }
        public Order? Order { get; set; }

        public PaymentType Type { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public PaymentMethod Method { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<PaymentAllocation> Allocations { get; set; }
            = new List<PaymentAllocation>();
    }
}
