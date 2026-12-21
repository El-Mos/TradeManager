using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums.Invoices
{
    public enum InvoiceStatus
    {
        Draft = 1,      // مسودة
        Issued = 2,     // صادرة / معتمدة
        Cancelled = 3   // ملغاة
    }
}
