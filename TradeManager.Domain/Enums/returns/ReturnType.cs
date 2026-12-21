using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums.returns
{
    public enum ReturnType
    {
        SalesReturn = 1,    // العميل بيرجع للمصنع
        PurchaseReturn = 2  // المصنع بيرجع للمورد
    }
}
