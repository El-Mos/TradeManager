using System.ComponentModel.DataAnnotations;
using TradeManager.Application.Models.Common;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Application.Models.Invoices;

public class InvoiceSpecParams : PagingParams
{
    public InvoiceType? Type { get; set; }
    public InvoicePurpose? Purpose { get; set; }
    public InvoiceStatus? Status { get; set; }
    public int? CompanyId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    // A method so EF does not read To.Value when To is empty
    public DateTime? ToExclusive() => To?.Date.AddDays(1);

    // Set by the review endpoints only
    private bool UnreviewedOnly { get; set; }
    private bool AlertsOnly { get; set; }

    public InvoiceSpecParams ForReview(bool alertsOnly)
    {
        UnreviewedOnly = true;
        AlertsOnly = alertsOnly;
        return this;
    }

    public bool IsUnreviewedOnly() => UnreviewedOnly;
    public bool IsAlertsOnly() => AlertsOnly;
}

public class InvoiceLineInputDto
{
    [Range(1, int.MaxValue)]
    public int ItemUnitId { get; set; }
    public int? OrderItemId { get; set; }
    [Range(typeof(decimal), "0.001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }
    // Empty means: use the suggested price
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitPrice { get; set; }
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Discount { get; set; }
    // Owner and Admin only
    public bool SavePriceForCompany { get; set; }
}

public class InvoiceUpdateDto
{
    public int? CompanyContactId { get; set; }
    [Required]
    public DateTime? InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Discount { get; set; }
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal TaxAmount { get; set; }
    [MaxLength(500)]
    public string? Notes { get; set; }
    [Required, MinLength(1), MaxLength(200)]
    public List<InvoiceLineInputDto> Items { get; set; } = new();
}

public class InvoiceCreateDto : InvoiceUpdateDto
{
    [Required, EnumDataType(typeof(InvoiceType))]
    public InvoiceType? Type { get; set; }
    [EnumDataType(typeof(InvoicePurpose))]
    public InvoicePurpose Purpose { get; set; } = InvoicePurpose.General;
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    public int? OrderId { get; set; }
}

public record InvoiceListItemDto(
    int Id, string InvoiceNumber, InvoiceType Type, InvoicePurpose Purpose,
    string CompanyName, DateTime InvoiceDate, decimal TotalAmount,
    InvoiceStatus Status, string CreatedByName, List<string> Alerts);

public record InvoiceLineDto(
    int Id, int ItemUnitId, string ItemName, string UnitName, int? OrderItemId,
    decimal Quantity, decimal UnitPrice, decimal Discount, decimal LineTotal,
    bool IsExceptionalPrice);

public record InvoiceDetailsDto(
    int Id, string InvoiceNumber, InvoiceType Type, InvoicePurpose Purpose,
    int CompanyId, string CompanyName, string? ContactName, int? OrderId,
    DateTime InvoiceDate, DateTime? DueDate,
    decimal SubTotal, decimal Discount, decimal TaxAmount, decimal TotalAmount,
    InvoiceStatus Status, string? Notes, string CreatedByName,
    DateTime? ReviewedAtUtc, List<string> Alerts, List<InvoiceLineDto> Items);

public record DeliveryReversalDto(
    int Id, int OrderId, string OrderNumber, DateTime FulfillmentDate,
    string Details, string ReversedByName, DateTime ReversedAtUtc);

public static class InvoiceAlertText
{
    public static List<string> From(InvoiceAlert alerts)
    {
        var texts = new List<string>();
        if (alerts.HasFlag(InvoiceAlert.PriceDiffers)) texts.Add("سعر مختلف عن المقترح");
        if (alerts.HasFlag(InvoiceAlert.Discount)) texts.Add("عليها خصم");
        if (alerts.HasFlag(InvoiceAlert.Cancelled)) texts.Add("اتلغت");
        if (alerts.HasFlag(InvoiceAlert.Edited)) texts.Add("اتعدلت");
        if (alerts.HasFlag(InvoiceAlert.ScrapSale)) texts.Add("بيع خردة");
        return texts;
    }
}
