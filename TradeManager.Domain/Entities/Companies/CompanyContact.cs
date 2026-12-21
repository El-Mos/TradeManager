using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Companies
{
    public class CompanyContact:BaseEntity
    {

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public string Name { get; set; } = null!;
        public string? JobTitle { get; set; }

        public bool IsOwner { get; set; }
        public bool IsPrimary { get; set; }

        public string? Email { get; set; }
        public string? Notes { get; set; }

        public ICollection<CompanyContactPhone> Phones { get; set; }
            = new List<CompanyContactPhone>();
    }
}
