using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums.returns
{
    public enum CompanyBalanceType
    {
        CustomerCredit = 1, // رصيد للعميل عند المصنع
        SupplierCredit = 2  // رصيد للمصنع عند المورد
    }
}
