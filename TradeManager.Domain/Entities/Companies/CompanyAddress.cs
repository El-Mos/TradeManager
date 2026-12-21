using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Companies
{
    public class CompanyAddress:BaseEntity
    {

        public int CompanyId { get; set; }

        public Company Company { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string? City { get; set; }

        public string? Notes { get; set; }

        public bool IsDefault { get; set; }
    }
}
