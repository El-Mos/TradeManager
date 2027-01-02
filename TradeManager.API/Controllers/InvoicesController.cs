using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Invoices;
using TradeManager.Application.Models.Invoices;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class InvoicesController : BaseApiController
{
    private readonly IInvoiceService _invoices;

    public InvoicesController(IInvoiceService invoices) => _invoices = invoices;

    private bool CanSavePrices =>
        User.IsInRole(RoleNames.Owner) || User.IsInRole(RoleNames.Admin);

    [HttpGet("Get-All-Invoices")]
    public async Task<IActionResult> GetAllInvoices(
        [FromQuery] InvoiceSpecParams parameters, CancellationToken ct) =>
        Ok(await _invoices.GetInvoicesAsync(parameters, ct));

    [HttpGet("Get-Invoice-Details/{id:int}")]
    public async Task<IActionResult> GetInvoiceDetails(int id, CancellationToken ct) =>
        Respond(await _invoices.GetInvoiceAsync(id, ct));

    [HttpPost("Create-Invoice")]
    public async Task<IActionResult> CreateInvoice(InvoiceCreateDto dto, CancellationToken ct) =>
        Respond(await _invoices.CreateAsync(dto, User.Identity?.Name ?? "-", CanSavePrices, ct));

    [HttpPut("Update-Invoice/{id:int}")]
    public async Task<IActionResult> UpdateInvoice(int id, InvoiceUpdateDto dto, CancellationToken ct) =>
        Respond(await _invoices.UpdateAsync(id, dto, CanSavePrices, ct));

    [HttpPost("Cancel-Invoice/{id:int}")]
    public async Task<IActionResult> CancelInvoice(int id, CancellationToken ct) =>
        Respond(await _invoices.CancelAsync(id, ct));
}
