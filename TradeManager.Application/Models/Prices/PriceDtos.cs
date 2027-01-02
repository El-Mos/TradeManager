using System.ComponentModel.DataAnnotations;
using TradeManager.Application.Models.Common;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Application.Models.Prices;

public class CompanyPriceSpecParams : PagingParams
{
    public int? CompanyId { get; set; }
    public InvoiceType? Type { get; set; }
}

public class PriceHistorySpecParams : PagingParams
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    public int? ItemId { get; set; }
    public InvoiceType? Type { get; set; }
}

public class SetCompanyPriceDto
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    [Range(1, int.MaxValue)]
    public int ItemUnitId { get; set; }
    [Required, EnumDataType(typeof(InvoiceType))]
    public InvoiceType? Type { get; set; }
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }
}

public class SuggestedPricesRequestDto
{
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
    [Required, EnumDataType(typeof(InvoiceType))]
    public InvoiceType? Type { get; set; }
    [Required, MinLength(1), MaxLength(200)]
    public List<int> ItemUnitIds { get; set; } = new();
}

public record SuggestedPriceDto(int ItemUnitId, decimal? Price);

public record CompanyPriceDto(
    int Id, int CompanyId, string CompanyName, int ItemUnitId, string ItemName,
    string UnitName, InvoiceType Type, decimal Price, DateTime UpdatedAtUtc);

// SavedPrice is the agreed price of that unit for the company, if any
public record PriceHistoryDto(
    int InvoiceId, string InvoiceNumber, DateTime InvoiceDate, InvoiceType Type,
    string ItemName, string UnitName, decimal Quantity, decimal UnitPrice,
    bool IsExceptionalPrice, decimal? SavedPrice);
