using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Prices;
using TradeManager.Application.Models.Prices;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class CompanyPricesController : BaseApiController
{
    private readonly IPriceService _prices;

    public CompanyPricesController(IPriceService prices) => _prices = prices;

    [HttpPost("Get-Suggested-Prices")]
    public async Task<IActionResult> GetSuggestedPrices(
        SuggestedPricesRequestDto dto, CancellationToken ct)
    {
        var prices = await _prices.SuggestAsync(
            dto.CompanyId, dto.Type!.Value, dto.ItemUnitIds, null, ct);
        return Ok(prices.Select(x => new SuggestedPriceDto(x.Key, x.Value)));
    }

    [HttpGet("Get-Saved-Prices")]
    public async Task<IActionResult> GetSavedPrices(
        [FromQuery] CompanyPriceSpecParams parameters, CancellationToken ct) =>
        Ok(await _prices.GetPricesAsync(parameters, ct));

    [HttpGet("Search-Price-History")]
    public async Task<IActionResult> SearchPriceHistory(
        [FromQuery] PriceHistorySpecParams parameters, CancellationToken ct) =>
        Ok(await _prices.GetHistoryAsync(parameters, ct));

    [Authorize(Policy = PolicyNames.ManagementAccess)]
    [HttpPut("Set-Company-Price")]
    public async Task<IActionResult> SetCompanyPrice(SetCompanyPriceDto dto, CancellationToken ct) =>
        Respond(await _prices.SetPriceAsync(dto, ct));

    [Authorize(Policy = PolicyNames.ManagementAccess)]
    [HttpDelete("Delete-Company-Price/{id:int}")]
    public async Task<IActionResult> DeleteCompanyPrice(int id, CancellationToken ct) =>
        Respond(await _prices.DeletePriceAsync(id, ct));
}
