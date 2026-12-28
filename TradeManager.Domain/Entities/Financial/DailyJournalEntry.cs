using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Invoices;
using TradeManager.Domain.Enums;

namespace TradeManager.Domain.Entities.Financial
{
    public class DailyJournalEntry : BaseEntity
    {
        public DailyJournalEntryType Type { get; set; }

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        // تاريخ الحركة أو الفاتورة
        public DateTime EntryDate { get; set; }

        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        // لو الحركة مرتبطة بفاتورة
        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        // لو الحركة مرتبطة بعملية دفع أو تحصيل
        public int? PaymentId { get; set; }
        public Payment? Payment { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}