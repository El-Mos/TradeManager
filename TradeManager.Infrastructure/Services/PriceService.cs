using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Interfaces.Prices;
using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Prices;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Enums.Invoices;
using TradeManager.Infrastructure.Persistence;

namespace TradeManager.Infrastructure.Services;

public sealed class PriceService : IPriceService
{
    private readonly AppIdentityDbContext _db;

    public PriceService(AppIdentityDbContext db) => _db = db;

    public async Task<Dictionary<int, decimal?>> SuggestAsync(
        int companyId, InvoiceType type, IEnumerable<int> itemUnitIds,
        int? excludeInvoiceId, CancellationToken ct)
    {
        var ids = itemUnitIds.Distinct().ToList();
        var result = ids.ToDictionary(id => id, _ => (decimal?)null);

        // 1) Agreed price
        var saved = await _db.Set<CompanyItemPrice>().AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.Type == type && ids.Contains(x.ItemUnitId))
            .ToListAsync(ct);
        foreach (var price in saved) result[price.ItemUnitId] = price.Price;

        // 2) Last price taken, ignoring one time prices
        var missing = ids.Where(id => result[id] is null).ToList();
        if (missing.Count > 0)
        {
            var last = await _db.InvoiceItems.AsNoTracking()
                .Where(x => missing.Contains(x.ItemUnitId)
                    && !x.IsExceptionalPrice
                    && x.Invoice.CompanyId == companyId
                    && x.Invoice.Type == type
                    && x.Invoice.Status == InvoiceStatus.Issued
                    && (excludeInvoiceId == null || x.InvoiceId != excludeInvoiceId))
                .Select(x => new { x.ItemUnitId, x.UnitPrice, x.Invoice.InvoiceDate, x.Id })
                .GroupBy(x => x.ItemUnitId)
                .Select(g => new
                {
                    ItemUnitId = g.Key,
                    Price = g.OrderByDescending(x => x.InvoiceDate)
                        .ThenByDescending(x => x.Id)
                        .Select(x => x.UnitPrice)
                        .First()
                })
                .ToListAsync(ct);
            foreach (var row in last) result[row.ItemUnitId] = row.Price;
        }

        // 3) Default price of the unit
        missing = ids.Where(id => result[id] is null).ToList();
        if (missing.Count > 0)
        {
            var units = await _db.ItemUnits.AsNoTracking()
                .Where(u => missing.Contains(u.Id)).ToListAsync(ct);
            foreach (var unit in units)
                result[unit.Id] = type == InvoiceType.Sales
                    ? unit.DefaultSellingPrice
                    : unit.DefaultPurchasePrice;
        }

        return result;
    }

    public async Task StageAsync(
        int companyId, InvoiceType type, Dictionary<int, decimal> prices, CancellationToken ct)
    {
        if (prices.Count == 0) return;

        var ids = prices.Keys.ToList();
        var existing = await _db.Set<CompanyItemPrice>()
            .Where(x => x.CompanyId == companyId && x.Type == type && ids.Contains(x.ItemUnitId))
            .ToListAsync(ct);

        foreach (var (unitId, value) in prices)
        {
            var row = existing.FirstOrDefault(x => x.ItemUnitId == unitId);
            if (row is null)
            {
                row = new CompanyItemPrice { CompanyId = companyId, ItemUnitId = unitId, Type = type };
                _db.Set<CompanyItemPrice>().Add(row);
            }
            row.Price = value;
            row.UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    public async Task<Pagination<CompanyPriceDto>> GetPricesAsync(
        CompanyPriceSpecParams parameters, CancellationToken ct)
    {
        var spec = new CompanyPricesSpecification(parameters);
        var count = await _db.Set<CompanyItemPrice>().CountAsync(spec.Criteria, ct);
        var data = await SpecificationEvaluator
            .GetQuery(_db.Set<CompanyItemPrice>().AsNoTracking(), spec)
            .Select(x => new CompanyPriceDto(
                x.Id, x.CompanyId, x.Company.Name, x.ItemUnitId, x.ItemUnit.Item.Name,
                x.ItemUnit.UnitName, x.Type, x.Price, x.UpdatedAtUtc))
            .ToListAsync(ct);

        return new Pagination<CompanyPriceDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }

    public async Task<Result<bool>> SetPriceAsync(SetCompanyPriceDto dto, CancellationToken ct)
    {
        if (!await _db.Companies.AnyAsync(c => c.Id == dto.CompanyId, ct)
            || !await _db.ItemUnits.AnyAsync(u => u.Id == dto.ItemUnitId, ct))
            return Result<bool>.NotFound("الشركة أو الوحدة غير موجودة.");

        await StageAsync(dto.CompanyId, dto.Type!.Value,
            new Dictionary<int, decimal> { [dto.ItemUnitId] = dto.Price }, ct);
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    public async Task<Result<bool>> DeletePriceAsync(int id, CancellationToken ct)
    {
        var row = await _db.Set<CompanyItemPrice>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null)
            return Result<bool>.NotFound("السعر غير موجود.");

        _db.Set<CompanyItemPrice>().Remove(row);
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    public async Task<Pagination<PriceHistoryDto>> GetHistoryAsync(
        PriceHistorySpecParams parameters, CancellationToken ct)
    {
        var spec = new PriceHistorySpecification(parameters);
        var count = await _db.InvoiceItems.CountAsync(spec.Criteria, ct);
        var saved = _db.Set<CompanyItemPrice>();
        var data = await SpecificationEvaluator
            .GetQuery(_db.InvoiceItems.AsNoTracking(), spec)
            .Select(x => new PriceHistoryDto(
                x.InvoiceId, x.Invoice.InvoiceNumber, x.Invoice.InvoiceDate, x.Invoice.Type,
                x.Item.Name, x.UnitName, x.Quantity, x.UnitPrice, x.IsExceptionalPrice,
                saved.Where(s => s.CompanyId == x.Invoice.CompanyId
                        && s.ItemUnitId == x.ItemUnitId && s.Type == x.Invoice.Type)
                    .Select(s => (decimal?)s.Price)
                    .FirstOrDefault()))
            .ToListAsync(ct);

        return new Pagination<PriceHistoryDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }
}
