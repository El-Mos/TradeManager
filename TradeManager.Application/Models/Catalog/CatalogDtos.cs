using System.ComponentModel.DataAnnotations;
using TradeManager.Application.Models.Common;

namespace TradeManager.Application.Models.Catalog;

public class ItemSpecParams : PagingParams
{
    public int? CategoryId { get; set; }
    public bool? IsActive { get; set; }
}

public class CategoryInputDto
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = null!;
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;
    [MaxLength(500)]
    public string? Description { get; set; }
}

public class UnitInputDto
{
    [Required, MaxLength(50)]
    public string UnitName { get; set; } = null!;

    // How many base units are in this unit
    [Range(typeof(decimal), "0.000001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal ConversionFactor { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal? DefaultPurchasePrice { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal? DefaultSellingPrice { get; set; }

    public bool IsBaseUnit { get; set; }
    public bool CanBePurchased { get; set; }
    public bool CanBeSold { get; set; }
}

public class ItemInfoDto
{
    [Required, MaxLength(50)]
    public string Code { get; set; } = null!;
    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
    [MaxLength(500)]
    public string? Description { get; set; }
}

public class ItemCreateDto : ItemInfoDto
{
    [Required, MinLength(1)]
    public List<UnitInputDto> Units { get; set; } = new();
}

public class ActiveStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}

public record CategoryDto(int Id, string Code, string Name, string? Description, bool IsActive);

public record ItemListItemDto(
    int Id, string Code, string Name, string CategoryName, string? BaseUnit, bool IsActive);

public record UnitDto(
    int Id, string UnitName, decimal ConversionFactor,
    decimal? DefaultPurchasePrice, decimal? DefaultSellingPrice,
    bool IsBaseUnit, bool CanBePurchased, bool CanBeSold);

public record ItemDetailsDto(
    int Id, string Code, string Name, int CategoryId, string CategoryName,
    string? Description, bool IsActive, List<UnitDto> Units);
