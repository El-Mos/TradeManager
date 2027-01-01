using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Interfaces.Catalog;
using TradeManager.Application.Models.Catalog;
using TradeManager.Application.Models.Common;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities.Catalog;
using TradeManager.Infrastructure.Persistence;

namespace TradeManager.Infrastructure.Services;

public sealed class CatalogService : ICatalogService
{
    private const string CategoryMissing = "التصنيف غير موجود.";
    private const string CategoryCodeUsed = "كود التصنيف مستخدم قبل كده.";
    private const string CategoryUnavailable = "التصنيف غير موجود أو موقوف.";
    private const string ItemMissing = "الصنف غير موجود.";
    private const string ItemCodeUsed = "كود الصنف مستخدم قبل كده.";
    private const string UnitMissing = "الوحدة غير موجودة.";
    private const string UnitNameUsed = "اسم الوحدة متكرر في نفس الصنف.";
    private const string OneBaseUnit = "لازم وحدة أساسية واحدة بس ومعامل تحويلها 1.";
    private const string BaseUnitFixed = "مينفعش تغير الوحدة الأساسية أو تمسحها.";
    private const string UnitInUse = "الوحدة مستخدمة في أوردرات أو فواتير ومينفعش تتمسح.";

    private readonly AppIdentityDbContext _db;

    public CatalogService(AppIdentityDbContext db) => _db = db;

    // ---------- Categories ----------
    public Task<List<CategoryDto>> GetCategoriesAsync(bool? isActive, CancellationToken ct) =>
        _db.ItemCategories.AsNoTracking()
            .Where(c => !isActive.HasValue || c.IsActive == isActive)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Code, c.Name, c.Description, c.IsActive))
            .ToListAsync(ct);

    public async Task<Result<CategoryDto>> CreateCategoryAsync(
        CategoryInputDto dto, CancellationToken ct)
    {
        var code = dto.Code.Trim();
        if (await _db.ItemCategories.AnyAsync(c => c.Code == code, ct))
            return Result<CategoryDto>.Conflict(CategoryCodeUsed);

        var category = new ItemCategory
        {
            Code = code, Name = dto.Name.Trim(), Description = dto.Description
        };
        _db.ItemCategories.Add(category);
        await _db.SaveChangesAsync(ct);
        return Result<CategoryDto>.Created(ToDto(category));
    }

    public async Task<Result<CategoryDto>> UpdateCategoryAsync(
        int id, CategoryInputDto dto, CancellationToken ct)
    {
        var category = await _db.ItemCategories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
            return Result<CategoryDto>.NotFound(CategoryMissing);

        var code = dto.Code.Trim();
        if (await _db.ItemCategories.AnyAsync(c => c.Code == code && c.Id != id, ct))
            return Result<CategoryDto>.Conflict(CategoryCodeUsed);

        category.Code = code;
        category.Name = dto.Name.Trim();
        category.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return Result<CategoryDto>.Ok(ToDto(category));
    }

    public async Task<Result<bool>> SetCategoryStatusAsync(int id, bool isActive, CancellationToken ct)
    {
        var category = await _db.ItemCategories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
            return Result<bool>.NotFound(CategoryMissing);

        category.IsActive = isActive;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Items ----------
    public async Task<Pagination<ItemListItemDto>> GetItemsAsync(
        ItemSpecParams parameters, CancellationToken ct)
    {
        var spec = new ItemsSpecification(parameters);
        var count = await _db.Items.CountAsync(spec.Criteria, ct);
        var data = await SpecificationEvaluator
            .GetQuery(_db.Items.AsNoTracking(), spec)
            .Select(i => new ItemListItemDto(
                i.Id, i.Code, i.Name, i.Category.Name,
                i.Units.Where(u => u.IsBaseUnit).Select(u => u.UnitName).FirstOrDefault(),
                i.IsActive))
            .ToListAsync(ct);

        return new Pagination<ItemListItemDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }

    public async Task<Result<ItemDetailsDto>> GetItemAsync(int id, CancellationToken ct)
    {
        var item = await LoadItemAsync(id, ct);
        return item is null
            ? Result<ItemDetailsDto>.NotFound(ItemMissing)
            : Result<ItemDetailsDto>.Ok(ToDetails(item));
    }

    public async Task<Result<ItemDetailsDto>> CreateItemAsync(ItemCreateDto dto, CancellationToken ct)
    {
        var code = dto.Code.Trim();
        if (await _db.Items.AnyAsync(i => i.Code == code, ct))
            return Result<ItemDetailsDto>.Conflict(ItemCodeUsed);
        if (!await _db.ItemCategories.AnyAsync(c => c.Id == dto.CategoryId && c.IsActive, ct))
            return Result<ItemDetailsDto>.Invalid(CategoryUnavailable);

        if (dto.Units.Count(u => u.IsBaseUnit) != 1
            || dto.Units.Single(u => u.IsBaseUnit).ConversionFactor != 1)
            return Result<ItemDetailsDto>.Invalid(OneBaseUnit);
        if (dto.Units.Select(u => u.UnitName.Trim().ToLower()).Distinct().Count() != dto.Units.Count)
            return Result<ItemDetailsDto>.Invalid(UnitNameUsed);

        var item = new Item
        {
            Code = code, Name = dto.Name.Trim(),
            CategoryId = dto.CategoryId, Description = dto.Description
        };
        foreach (var input in dto.Units)
        {
            var unit = new ItemUnit { IsBaseUnit = input.IsBaseUnit };
            Apply(unit, input);
            item.Units.Add(unit);
        }

        _db.Items.Add(item);
        await _db.SaveChangesAsync(ct);
        return Result<ItemDetailsDto>.Created(ToDetails((await LoadItemAsync(item.Id, ct))!));
    }

    public async Task<Result<ItemDetailsDto>> UpdateItemAsync(
        int id, ItemInfoDto dto, CancellationToken ct)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null)
            return Result<ItemDetailsDto>.NotFound(ItemMissing);

        var code = dto.Code.Trim();
        if (await _db.Items.AnyAsync(i => i.Code == code && i.Id != id, ct))
            return Result<ItemDetailsDto>.Conflict(ItemCodeUsed);
        if (dto.CategoryId != item.CategoryId
            && !await _db.ItemCategories.AnyAsync(c => c.Id == dto.CategoryId && c.IsActive, ct))
            return Result<ItemDetailsDto>.Invalid(CategoryUnavailable);

        item.Code = code;
        item.Name = dto.Name.Trim();
        item.CategoryId = dto.CategoryId;
        item.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return Result<ItemDetailsDto>.Ok(ToDetails((await LoadItemAsync(id, ct))!));
    }

    public async Task<Result<bool>> SetItemStatusAsync(int id, bool isActive, CancellationToken ct)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null)
            return Result<bool>.NotFound(ItemMissing);

        item.IsActive = isActive;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Units ----------
    public async Task<Result<ItemDetailsDto>> AddUnitAsync(
        int itemId, UnitInputDto dto, CancellationToken ct)
    {
        var item = await LoadItemAsync(itemId, ct);
        if (item is null)
            return Result<ItemDetailsDto>.NotFound(ItemMissing);
        if (dto.IsBaseUnit)
            return Result<ItemDetailsDto>.Invalid(BaseUnitFixed);
        if (NameTaken(item, dto.UnitName, null))
            return Result<ItemDetailsDto>.Conflict(UnitNameUsed);

        var unit = new ItemUnit();
        Apply(unit, dto);
        item.Units.Add(unit);
        await _db.SaveChangesAsync(ct);
        return Result<ItemDetailsDto>.Created(ToDetails(item));
    }

    public async Task<Result<ItemDetailsDto>> UpdateUnitAsync(
        int itemId, int unitId, UnitInputDto dto, CancellationToken ct)
    {
        var item = await LoadItemAsync(itemId, ct);
        var unit = item?.Units.FirstOrDefault(u => u.Id == unitId);
        if (item is null || unit is null)
            return Result<ItemDetailsDto>.NotFound(UnitMissing);
        if (dto.IsBaseUnit != unit.IsBaseUnit)
            return Result<ItemDetailsDto>.Invalid(BaseUnitFixed);
        if (unit.IsBaseUnit && dto.ConversionFactor != 1)
            return Result<ItemDetailsDto>.Invalid(OneBaseUnit);
        if (NameTaken(item, dto.UnitName, unitId))
            return Result<ItemDetailsDto>.Conflict(UnitNameUsed);

        Apply(unit, dto);
        await _db.SaveChangesAsync(ct);
        return Result<ItemDetailsDto>.Ok(ToDetails(item));
    }

    public async Task<Result<bool>> DeleteUnitAsync(int itemId, int unitId, CancellationToken ct)
    {
        var unit = await _db.ItemUnits
            .FirstOrDefaultAsync(u => u.Id == unitId && u.ItemId == itemId, ct);
        if (unit is null)
            return Result<bool>.NotFound(UnitMissing);
        if (unit.IsBaseUnit)
            return Result<bool>.Invalid(BaseUnitFixed);
        if (await _db.OrderItems.AnyAsync(x => x.ItemUnitId == unitId, ct)
            || await _db.InvoiceItems.AnyAsync(x => x.ItemUnitId == unitId, ct))
            return Result<bool>.Conflict(UnitInUse);

        _db.ItemUnits.Remove(unit);
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Helpers ----------
    private Task<Item?> LoadItemAsync(int id, CancellationToken ct) =>
        _db.Items
            .Include(i => i.Category)
            .Include(i => i.Units)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

    private static bool NameTaken(Item item, string name, int? exceptId) =>
        item.Units.Any(u => u.Id != exceptId
            && string.Equals(u.UnitName, name.Trim(), StringComparison.OrdinalIgnoreCase));

    private static void Apply(ItemUnit unit, UnitInputDto dto)
    {
        unit.UnitName = dto.UnitName.Trim();
        unit.ConversionFactor = dto.ConversionFactor;
        unit.DefaultPurchasePrice = dto.DefaultPurchasePrice;
        unit.DefaultSellingPrice = dto.DefaultSellingPrice;
        unit.CanBePurchased = dto.CanBePurchased;
        unit.CanBeSold = dto.CanBeSold;
    }

    private static CategoryDto ToDto(ItemCategory c) =>
        new(c.Id, c.Code, c.Name, c.Description, c.IsActive);

    private static ItemDetailsDto ToDetails(Item i) =>
        new(i.Id, i.Code, i.Name, i.CategoryId, i.Category.Name, i.Description, i.IsActive,
            i.Units.OrderBy(u => u.ConversionFactor)
                .Select(u => new UnitDto(u.Id, u.UnitName, u.ConversionFactor,
                    u.DefaultPurchasePrice, u.DefaultSellingPrice,
                    u.IsBaseUnit, u.CanBePurchased, u.CanBeSold))
                .ToList());
}
