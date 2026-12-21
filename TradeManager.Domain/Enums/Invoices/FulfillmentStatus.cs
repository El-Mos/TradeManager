using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums.Invoices
{
    public enum FulfillmentStatus
    {
        NotDelivered = 1,           // لم يتم التسليم
        PartiallyDelivered = 2,     // تم تسليم جزئي
        FullyDelivered = 3,         // تم تسليم كلي
        Cancelled = 4               // ملغي
    }
}
