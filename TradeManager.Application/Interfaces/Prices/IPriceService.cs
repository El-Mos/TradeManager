using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Prices;
using TradeManager.Domain.Enums.Invoices;

namespace TradeManager.Application.Interfaces.Prices;

public interface IPriceService
{
    // Saved price, then last non exceptional invoice price, then the unit default
    Task<Dictionary<int, decimal?>> SuggestAsync(
        int companyId, InvoiceType type, IEnumerable<int> itemUnitIds,
        int? excludeInvoiceId, CancellationToken ct);

    // Adds or updates without saving; the caller saves
    Task StageAsync(int companyId, InvoiceType type,
        Dictionary<int, decimal> prices, CancellationToken ct);

    Task<Pagination<CompanyPriceDto>> GetPricesAsync(CompanyPriceSpecParams parameters, CancellationToken ct);
    Task<Result<bool>> SetPriceAsync(SetCompanyPriceDto dto, CancellationToken ct);
    Task<Result<bool>> DeletePriceAsync(int id, CancellationToken ct);
    Task<Pagination<PriceHistoryDto>> GetHistoryAsync(PriceHistorySpecParams parameters, CancellationToken ct);
}
