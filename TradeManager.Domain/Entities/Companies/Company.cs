using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Companies
{
    public class Company:BaseEntity
    {
       
        public string Name { get; set; } = null!;

        public string? TaxNumber { get; set; }

        public bool IsCustomer { get; set; }
        public bool IsSupplier { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<CompanyAddress> Addresses { get; set; }
            = new List<CompanyAddress>();

        public ICollection<CompanyContact> Contacts { get; set; }
            = new List<CompanyContact>();
    }
}
