using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Invoices.Returns
{
    public class ReturnItem
    {
        public int Id { get; set; }

        public int ReturnId { get; set; }
        public Return Return { get; set; } = null!;

        public int InvoiceItemId { get; set; }
        public InvoiceItem InvoiceItem { get; set; } = null!;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Discount { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
