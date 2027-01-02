using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Orders;
using TradeManager.Domain.Enums;

namespace TradeManager.Application.Interfaces.Orders;

public interface IOrderService
{
    Task<Pagination<OrderListItemDto>> GetOrdersAsync(OrderSpecParams parameters, CancellationToken ct);
    Task<Result<OrderDetailsDto>> GetOrderAsync(int id, CancellationToken ct);
    Task<Result<OrderDetailsDto>> CreateAsync(OrderCreateDto dto, CancellationToken ct);
    Task<Result<OrderDetailsDto>> UpdateAsync(int id, OrderUpdateDto dto, CancellationToken ct);
    Task<Result<OrderDetailsDto>> SetPreparationStatusAsync(int id, PreparationStatus status, CancellationToken ct);
    Task<Result<OrderDetailsDto>> AddFulfillmentAsync(int id, FulfillmentCreateDto dto, CancellationToken ct);
    Task<Result<OrderDetailsDto>> DeleteFulfillmentAsync(int id, int fulfillmentId, string userName, CancellationToken ct);
    Task<Result<OrderDetailsDto>> CancelItemQuantityAsync(int id, int orderItemId, decimal quantity, CancellationToken ct);
    Task<Result<OrderDetailsDto>> CancelOrderAsync(int id, CancellationToken ct);
}
