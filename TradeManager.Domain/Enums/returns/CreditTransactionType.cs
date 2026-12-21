using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums.returns
{
    public enum CreditTransactionType
    {
        CreditAdded = 1,      // إضافة رصيد
        CreditUsed = 2,       // استخدام رصيد
        CreditAdjustment = 3  // تسوية أو تصحيح
    }
}
