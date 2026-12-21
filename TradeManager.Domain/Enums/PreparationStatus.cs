using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Enums
{
    public enum PreparationStatus
    {
        InProgress = 1,             // تحت التنفيذ
        PartiallyReady = 2,         // جاهز جزء
        RemainingBatchPrepared = 3,// تم تجهيز الدفعة المتبقية
        FullyReady = 4              // جاهز كلي
    }
}
