using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Domain.Entities.Catalog
{
    public class ItemUnit:BaseEntity
    {

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public string UnitName { get; set; } = null!;

        public decimal ConversionFactor { get; set; }

        public decimal? DefaultPurchasePrice { get; set; }

        public decimal? DefaultSellingPrice { get; set; }

        public bool IsBaseUnit { get; set; }

        public bool CanBePurchased { get; set; }

        public bool CanBeSold { get; set; }
    }
}
