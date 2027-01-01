using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Catalog;
using TradeManager.Application.Models.Catalog;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class ItemCategoriesController : BaseApiController
{
    private readonly ICatalogService _catalog;

    public ItemCategoriesController(ICatalogService service) => _catalog = service;

    [HttpGet("Get-All-Categories")]
    public async Task<IActionResult> GetAllCategories([FromQuery] bool? isActive, CancellationToken ct) =>
        Ok(await _catalog.GetCategoriesAsync(isActive, ct));

    [HttpPost("Create-Category")]
    public async Task<IActionResult> CreateCategory(CategoryInputDto dto, CancellationToken ct) =>
        Respond(await _catalog.CreateCategoryAsync(dto, ct));

    [HttpPut("Update-Category/{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, CategoryInputDto dto, CancellationToken ct) =>
        Respond(await _catalog.UpdateCategoryAsync(id, dto, ct));

    [HttpPatch("Change-Category-Status/{id:int}")]
    public async Task<IActionResult> ChangeCategoryStatus(int id, ActiveStatusDto dto, CancellationToken ct) =>
        Respond(await _catalog.SetCategoryStatusAsync(id, dto.IsActive!.Value, ct));
}
