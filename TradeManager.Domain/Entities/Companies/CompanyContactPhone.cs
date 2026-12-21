using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Companies
{
    public class CompanyContactPhone:BaseEntity
    {

        public int CompanyContactId { get; set; }
        public CompanyContact CompanyContact { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string? Label { get; set; } // Mobile, WhatsApp, Landline

        public bool IsPrimary { get; set; }
    }
}
