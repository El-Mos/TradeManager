using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Enums.returns;

namespace TradeManager.Domain.Entities.Invoices.Returns
{
    public class CompanyCreditTransaction:BaseEntity
    {
        // دا هيبقا فيه سجل الحركي لكل العمليات السابقه للشركه علي شان نبقا عارفين ليه دا موجود
        public int CompanyId { get; set; }

        public CreditTransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public int? ReturnSettlementId { get; set; }
        public int? InvoiceId { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? Notes { get; set; }
    }
}
