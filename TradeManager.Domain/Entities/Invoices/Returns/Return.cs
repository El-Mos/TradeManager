using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Enums.returns;

namespace TradeManager.Domain.Entities.Invoices.Returns
{
    public class Return:BaseEntity
    {
        public string ReturnNumber { get; set; } = null!;

        public ReturnType Type { get; set; }

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; } = null!;

        public DateTime ReturnDate { get; set; }

        public ReturnStatus Status { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Reason { get; set; }
        public string? Notes { get; set; }

        public ICollection<ReturnItem> Items { get; set; }
            = new List<ReturnItem>();
    }
}
