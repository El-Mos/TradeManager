using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Catalog;
using TradeManager.Application.Models.Catalog;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class ItemsController : BaseApiController
{
    private readonly ICatalogService _catalog;

    public ItemsController(ICatalogService service) => _catalog = service;

    [HttpGet("Get-All-Items")]
    public async Task<IActionResult> GetAllItems([FromQuery] ItemSpecParams parameters, CancellationToken ct) =>
        Ok(await _catalog.GetItemsAsync(parameters, ct));

    [HttpGet("Get-Item-Details/{id:int}")]
    public async Task<IActionResult> GetItemDetails(int id, CancellationToken ct) =>
        Respond(await _catalog.GetItemAsync(id, ct));

    [HttpPost("Create-Item")]
    public async Task<IActionResult> CreateItem(ItemCreateDto dto, CancellationToken ct) =>
        Respond(await _catalog.CreateItemAsync(dto, ct));

    [HttpPut("Update-Item-Info/{id:int}")]
    public async Task<IActionResult> UpdateItemInfo(int id, ItemInfoDto dto, CancellationToken ct) =>
        Respond(await _catalog.UpdateItemAsync(id, dto, ct));

    [HttpPatch("Change-Item-Status/{id:int}")]
    public async Task<IActionResult> ChangeItemStatus(int id, ActiveStatusDto dto, CancellationToken ct) =>
        Respond(await _catalog.SetItemStatusAsync(id, dto.IsActive!.Value, ct));

    [HttpPost("Add-Item-Unit/{id:int}")]
    public async Task<IActionResult> AddItemUnit(int id, UnitInputDto dto, CancellationToken ct) =>
        Respond(await _catalog.AddUnitAsync(id, dto, ct));

    [HttpPut("Update-Item-Unit/{id:int}/{unitId:int}")]
    public async Task<IActionResult> UpdateItemUnit(int id, int unitId, UnitInputDto dto, CancellationToken ct) =>
        Respond(await _catalog.UpdateUnitAsync(id, unitId, dto, ct));

    [HttpDelete("Delete-Item-Unit/{id:int}/{unitId:int}")]
    public async Task<IActionResult> DeleteItemUnit(int id, int unitId, CancellationToken ct) =>
        Respond(await _catalog.DeleteUnitAsync(id, unitId, ct));
}
