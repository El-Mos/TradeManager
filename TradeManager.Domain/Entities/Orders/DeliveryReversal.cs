namespace TradeManager.Domain.Entities.Orders
{
    public class DeliveryReversal : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public DateTime FulfillmentDate { get; set; }
        public string Details { get; set; } = null!;
        public string ReversedByName { get; set; } = null!;
        public DateTime ReversedAtUtc { get; set; }
        public DateTime? ReviewedAtUtc { get; set; }
    }
}
