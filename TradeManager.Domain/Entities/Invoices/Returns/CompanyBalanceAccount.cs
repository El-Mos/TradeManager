using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Enums.returns;

namespace TradeManager.Domain.Entities.Invoices.Returns
{
    public class CompanyBalanceAccount:BaseEntity
    {

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public CompanyBalanceType Type { get; set; }

        public decimal CurrentBalance { get; set; }

        public DateTime LastUpdatedAtUtc { get; set; }
    }
}
