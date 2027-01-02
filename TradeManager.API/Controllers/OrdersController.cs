using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Orders;
using TradeManager.Application.Models.Orders;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class OrdersController : BaseApiController
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService service) => _orders = service;

    [HttpGet("Get-All-Orders")]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderSpecParams parameters, CancellationToken ct) =>
        Ok(await _orders.GetOrdersAsync(parameters, ct));

    [HttpGet("Get-Order-Details/{id:int}")]
    public async Task<IActionResult> GetOrderDetails(int id, CancellationToken ct) =>
        Respond(await _orders.GetOrderAsync(id, ct));

    [HttpPost("Create-Order")]
    public async Task<IActionResult> CreateOrder(OrderCreateDto dto, CancellationToken ct) =>
        Respond(await _orders.CreateAsync(dto, ct));

    [HttpPut("Update-Order/{id:int}")]
    public async Task<IActionResult> UpdateOrder(int id, OrderUpdateDto dto, CancellationToken ct) =>
        Respond(await _orders.UpdateAsync(id, dto, ct));

    [HttpPatch("Change-Preparation-Status/{id:int}")]
    public async Task<IActionResult> ChangePreparationStatus(int id, PreparationStatusDto dto, CancellationToken ct) =>
        Respond(await _orders.SetPreparationStatusAsync(id, dto.Status!.Value, ct));

    [HttpPost("Register-Delivery/{id:int}")]
    public async Task<IActionResult> RegisterDelivery(int id, FulfillmentCreateDto dto, CancellationToken ct) =>
        Respond(await _orders.AddFulfillmentAsync(id, dto, ct));

    [HttpDelete("Reverse-Delivery/{id:int}/{fulfillmentId:int}")]
    public async Task<IActionResult> ReverseDelivery(int id, int fulfillmentId, CancellationToken ct) =>
        Respond(await _orders.DeleteFulfillmentAsync(id, fulfillmentId, User.Identity?.Name ?? "-", ct));

    [HttpPost("Cancel-Item-Quantity/{id:int}/{orderItemId:int}")]
    public async Task<IActionResult> CancelItemQuantity(int id, int orderItemId, CancelQuantityDto dto, CancellationToken ct) =>
        Respond(await _orders.CancelItemQuantityAsync(id, orderItemId, dto.Quantity, ct));

    [HttpPost("Cancel-Remaining-Order/{id:int}")]
    public async Task<IActionResult> CancelRemainingOrder(int id, CancellationToken ct) =>
        Respond(await _orders.CancelOrderAsync(id, ct));
}
