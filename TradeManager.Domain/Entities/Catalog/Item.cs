using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Domain.Enums;

namespace TradeManager.Domain.Entities.Catalog
{
    public class Item:BaseEntity
    {
        public string Code { get; set; } = null!;

        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }

        public ItemCategory Category { get; set; } = null!;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<ItemUnit> Units { get; set; } = new List<ItemUnit>();
    }
}
