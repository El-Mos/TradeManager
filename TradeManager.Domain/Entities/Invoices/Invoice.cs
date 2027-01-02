using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Orders;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Domain.Entities.Invoices
{
    public class Invoice:BaseEntity
    {

        public string InvoiceNumber { get; set; } = null!;

        public InvoiceType Type { get; set; }

        public InvoicePurpose Purpose { get; set; } = InvoicePurpose.General;

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public int? CompanyContactId { get; set; }
        public CompanyContact? CompanyContact { get; set; }

        public int? OrderId { get; set; }
        public Order? Order { get; set; }

        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }

        // Invoice Totals
        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public InvoiceStatus Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        // Monitoring only; never blocks work
        public Enums.Invoices.InvoiceAlert Alerts { get; set; }
        public DateTime? ReviewedAtUtc { get; set; }

        public ICollection<InvoiceItem> Items { get; set; }
            = new List<InvoiceItem>();
    }
}
