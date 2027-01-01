using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeManager.Application.Constants.Authorization;
using TradeManager.Application.Interfaces.Companies;
using TradeManager.Application.Models.Companies;

namespace TradeManager.API.Controllers;

[Authorize(Policy = PolicyNames.AllUsersAccess)]
public class CompaniesController : BaseApiController
{
    private readonly ICompanyService _companies;

    public CompaniesController(ICompanyService service) => _companies = service;

    [HttpGet("Get-All-Companies")]
    public async Task<IActionResult> GetAllCompanies([FromQuery] CompanySpecParams parameters, CancellationToken ct) =>
        Ok(await _companies.ListAsync(parameters, ct));

    [HttpGet("Get-Company-Details/{id:int}")]
    public async Task<IActionResult> GetCompanyDetails(int id, CancellationToken ct) =>
        Respond(await _companies.GetAsync(id, ct));

    [HttpPost("Create-Company")]
    public async Task<IActionResult> CreateCompany(CompanyCreateDto dto, CancellationToken ct) =>
        Respond(await _companies.CreateAsync(dto, ct));

    [HttpPut("Update-Company-Info/{id:int}")]
    public async Task<IActionResult> UpdateCompanyInfo(int id, CompanyUpdateDto dto, CancellationToken ct) =>
        Respond(await _companies.UpdateAsync(id, dto, ct));

    [HttpPatch("Change-Company-Status/{id:int}")]
    public async Task<IActionResult> ChangeCompanyStatus(int id, CompanyStatusDto dto, CancellationToken ct) =>
        Respond(await _companies.SetStatusAsync(id, dto.IsActive!.Value, ct));

    [HttpPost("Add-Company-Address/{id:int}")]
    public async Task<IActionResult> AddCompanyAddress(int id, AddressInputDto dto, CancellationToken ct) =>
        Respond(await _companies.AddAddressAsync(id, dto, ct));

    [HttpPut("Update-Company-Address/{id:int}/{addressId:int}")]
    public async Task<IActionResult> UpdateCompanyAddress(int id, int addressId, AddressInputDto dto, CancellationToken ct) =>
        Respond(await _companies.UpdateAddressAsync(id, addressId, dto, ct));

    [HttpDelete("Delete-Company-Address/{id:int}/{addressId:int}")]
    public async Task<IActionResult> DeleteCompanyAddress(int id, int addressId, CancellationToken ct) =>
        Respond(await _companies.DeleteAddressAsync(id, addressId, ct));

    [HttpPost("Add-Company-Contact/{id:int}")]
    public async Task<IActionResult> AddCompanyContact(int id, ContactInputDto dto, CancellationToken ct) =>
        Respond(await _companies.AddContactAsync(id, dto, ct));

    [HttpPut("Update-Company-Contact/{id:int}/{contactId:int}")]
    public async Task<IActionResult> UpdateCompanyContact(int id, int contactId, ContactInputDto dto, CancellationToken ct) =>
        Respond(await _companies.UpdateContactAsync(id, contactId, dto, ct));

    [HttpDelete("Deactivate-Company-Contact/{id:int}/{contactId:int}")]
    public async Task<IActionResult> DeactivateCompanyContact(int id, int contactId, CancellationToken ct) =>
        Respond(await _companies.DeactivateContactAsync(id, contactId, ct));
}
