using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Invoices;
using TradeManager.Application.Models.Invoices;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.ManagementAccess)]
public class ReviewController : BaseApiController
{
    private readonly IInvoiceService _invoices;

    public ReviewController(IInvoiceService invoices) => _invoices = invoices;

    [HttpGet("Get-New-Invoices")]
    public async Task<IActionResult> GetNewInvoices(
        [FromQuery] InvoiceSpecParams parameters, CancellationToken ct) =>
        Ok(await _invoices.GetInvoicesAsync(parameters.ForReview(alertsOnly: false), ct));

    [HttpGet("Get-Invoice-Alerts")]
    public async Task<IActionResult> GetInvoiceAlerts(
        [FromQuery] InvoiceSpecParams parameters, CancellationToken ct) =>
        Ok(await _invoices.GetInvoicesAsync(parameters.ForReview(alertsOnly: true), ct));

    [HttpPost("Mark-Invoice-Reviewed/{id:int}")]
    public async Task<IActionResult> MarkInvoiceReviewed(int id, CancellationToken ct) =>
        Respond(await _invoices.MarkReviewedAsync(id, ct));

    [HttpGet("Get-Reversed-Deliveries")]
    public async Task<IActionResult> GetReversedDeliveries(CancellationToken ct) =>
        Ok(await _invoices.GetUnreviewedReversalsAsync(ct));

    [HttpPost("Mark-Reversal-Reviewed/{id:int}")]
    public async Task<IActionResult> MarkReversalReviewed(int id, CancellationToken ct) =>
        Respond(await _invoices.MarkReversalReviewedAsync(id, ct));
}
