using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Invoices;

namespace TradeManager.Application.Interfaces.Invoices;

public interface IInvoiceService
{
    Task<Pagination<InvoiceListItemDto>> GetInvoicesAsync(InvoiceSpecParams parameters, CancellationToken ct);
    Task<Result<InvoiceDetailsDto>> GetInvoiceAsync(int id, CancellationToken ct);
    Task<Result<InvoiceDetailsDto>> CreateAsync(
        InvoiceCreateDto dto, string userName, bool canSavePrices, CancellationToken ct);
    Task<Result<InvoiceDetailsDto>> UpdateAsync(
        int id, InvoiceUpdateDto dto, bool canSavePrices, CancellationToken ct);
    Task<Result<bool>> CancelAsync(int id, CancellationToken ct);

    Task<Result<bool>> MarkReviewedAsync(int id, CancellationToken ct);
    Task<List<DeliveryReversalDto>> GetUnreviewedReversalsAsync(CancellationToken ct);
    Task<Result<bool>> MarkReversalReviewedAsync(int id, CancellationToken ct);
}
