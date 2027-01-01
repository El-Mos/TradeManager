using TradeManager.Application.Models.Catalog;
using TradeManager.Application.Models.Common;

namespace TradeManager.Application.Interfaces.Catalog;

public interface ICatalogService
{
    Task<List<CategoryDto>> GetCategoriesAsync(bool? isActive, CancellationToken ct);
    Task<Result<CategoryDto>> CreateCategoryAsync(CategoryInputDto dto, CancellationToken ct);
    Task<Result<CategoryDto>> UpdateCategoryAsync(int id, CategoryInputDto dto, CancellationToken ct);
    Task<Result<bool>> SetCategoryStatusAsync(int id, bool isActive, CancellationToken ct);

    Task<Pagination<ItemListItemDto>> GetItemsAsync(ItemSpecParams parameters, CancellationToken ct);
    Task<Result<ItemDetailsDto>> GetItemAsync(int id, CancellationToken ct);
    Task<Result<ItemDetailsDto>> CreateItemAsync(ItemCreateDto dto, CancellationToken ct);
    Task<Result<ItemDetailsDto>> UpdateItemAsync(int id, ItemInfoDto dto, CancellationToken ct);
    Task<Result<bool>> SetItemStatusAsync(int id, bool isActive, CancellationToken ct);

    Task<Result<ItemDetailsDto>> AddUnitAsync(int itemId, UnitInputDto dto, CancellationToken ct);
    Task<Result<ItemDetailsDto>> UpdateUnitAsync(int itemId, int unitId, UnitInputDto dto, CancellationToken ct);
    Task<Result<bool>> DeleteUnitAsync(int itemId, int unitId, CancellationToken ct);
}
