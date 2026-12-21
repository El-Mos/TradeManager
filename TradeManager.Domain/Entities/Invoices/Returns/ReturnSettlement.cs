using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Enums.returns;

namespace TradeManager.Domain.Entities.Invoices.Returns
{

    public class ReturnSettlement
    {
        public int Id { get; set; }

        public int ReturnId { get; set; }
        public Return Return { get; set; } = null!;

        public ReturnSettlementType Type { get; set; }

        public decimal Amount { get; set; }

        // Used only when Type = Deduction
        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        // Used only when Type = Refund
        public int? PaymentId { get; set; }
        public Payment? Payment { get; set; }

        public DateTime SettlementDate { get; set; }

        public string? Notes { get; set; }
    }

}
