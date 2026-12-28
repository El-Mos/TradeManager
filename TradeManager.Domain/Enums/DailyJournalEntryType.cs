using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums
{
    public enum DailyJournalEntryType
    {
        MoneyIn = 1,          // فلوس داخلة
        MoneyOut = 2,         // فلوس خارجة
        SalesInvoice = 3,     // فاتورة بيع
        PurchaseInvoice = 4   // فاتورة شراء
    }
}
