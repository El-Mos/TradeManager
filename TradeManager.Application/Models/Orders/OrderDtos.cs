using System.ComponentModel.DataAnnotations;
using TradeManager.Application.Models.Common;
using TradeManager.Domain.Enums;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Application.Models.Orders;

public class OrderSpecParams : PagingParams
{
    public OrderType? Type { get; set; }
    public int? CompanyId { get; set; }
    public PreparationStatus? PreparationStatus { get; set; }
    public FulfillmentStatus? FulfillmentStatus { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    // A method so EF does not read To.Value when To is empty
    public DateTime? ToExclusive() => To?.Date.AddDays(1);
}

public class OrderLineInputDto
{
    [Range(1, int.MaxValue)]
    public int ItemId { get; set; }
    [Range(1, int.MaxValue)]
    public int ItemUnitId { get; set; }
    [Range(typeof(decimal), "0.001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }
    // Empty means: use the default price of the unit
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitPrice { get; set; }
}

public class OrderUpdateDto
{
    public int? CompanyContactId { get; set; }
    [Required]
    public DateTime? OrderDate { get; set; }
    public DateTime? ExpectedDate { get; set; }
    [MaxLength(500)]
    public string? Notes { get; set; }
    [Required, MinLength(1)]
    public List<OrderLineInputDto> Items { get; set; } = new();
}

public class OrderCreateDto : OrderUpdateDto
{
    [Required, EnumDataType(typeof(OrderType))]
    public OrderType? Type { get; set; }
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
}

public class PreparationStatusDto
{
    [Required, EnumDataType(typeof(PreparationStatus))]
    public PreparationStatus? Status { get; set; }
}

public class FulfillmentLineDto
{
    [Range(1, int.MaxValue)]
    public int OrderItemId { get; set; }
    [Range(typeof(decimal), "0.001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }
}

public class FulfillmentCreateDto
{
    [Required]
    public DateTime? FulfillmentDate { get; set; }
    [MaxLength(500)]
    public string? Notes { get; set; }
    [Required, MinLength(1)]
    public List<FulfillmentLineDto> Items { get; set; } = new();
}

public class CancelQuantityDto
{
    [Range(typeof(decimal), "0.001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }
}

public record OrderListItemDto(
    int Id, string OrderNumber, OrderType Type, string CompanyName,
    DateTime OrderDate, DateTime? ExpectedDate,
    PreparationStatus PreparationStatus, FulfillmentStatus FulfillmentStatus);

public record OrderLineDto(
    int Id, int ItemId, string ItemName, string UnitName, decimal UnitPrice,
    decimal Quantity, decimal DeliveredQuantity,
    decimal CancelledQuantity, decimal RemainingQuantity);

public record FulfillmentDto(
    int Id, DateTime FulfillmentDate, string? Notes, List<DeliveredLineDto> Items);

public record DeliveredLineDto(int OrderItemId, decimal Quantity);

public record OrderDetailsDto(
    int Id, string OrderNumber, OrderType Type, int CompanyId, string CompanyName,
    int? CompanyContactId, string? ContactName,
    DateTime OrderDate, DateTime? ExpectedDate, string? Notes,
    PreparationStatus PreparationStatus, FulfillmentStatus FulfillmentStatus,
    List<OrderLineDto> Items, List<FulfillmentDto> Fulfillments);
