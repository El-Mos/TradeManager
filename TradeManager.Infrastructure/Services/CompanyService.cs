using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Interfaces.Companies;
using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Companies;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Infrastructure.Persistence;

namespace TradeManager.Infrastructure.Services;

public sealed class CompanyService : ICompanyService
{
    private const string CompanyMissing = "الشركة غير موجودة.";
    private const string AddressMissing = "العنوان غير موجود.";
    private const string ContactMissing = "جهة الاتصال غير موجودة.";
    private const string TaxUsed = "الرقم الضريبي مستخدم لشركة تانية.";

    private readonly AppIdentityDbContext _db;

    public CompanyService(AppIdentityDbContext db) => _db = db;

    public async Task<Pagination<CompanyListItemDto>> ListAsync(
        CompanySpecParams parameters, CancellationToken ct)
    {
        var spec = new CompaniesSpecification(parameters);
        var count = await _db.Companies.CountAsync(spec.Criteria, ct);
        var data = await SpecificationEvaluator
            .GetQuery(_db.Companies.AsNoTracking(), spec)
            .Select(c => new CompanyListItemDto(
                c.Id, c.Name, c.TaxNumber, c.IsCustomer, c.IsSupplier, c.IsActive))
            .ToListAsync(ct);

        return new Pagination<CompanyListItemDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }

    public async Task<Result<CompanyDetailsDto>> GetAsync(int id, CancellationToken ct)
    {
        var company = await LoadCompanyAsync(id, ct);
        return company is null
            ? Result<CompanyDetailsDto>.NotFound(CompanyMissing)
            : Result<CompanyDetailsDto>.Ok(ToDetails(company));
    }

    public async Task<Result<CompanyDetailsDto>> CreateAsync(
        CompanyCreateDto dto, CancellationToken ct)
    {
        var taxNumber = Clean(dto.TaxNumber);
        if (await TaxNumberUsedAsync(taxNumber, null, ct))
            return Result<CompanyDetailsDto>.Conflict(TaxUsed);

        var company = new Company { CreatedAtUtc = DateTime.UtcNow };
        Apply(company, dto, taxNumber);

        foreach (var input in dto.Addresses)
        {
            var address = new CompanyAddress();
            Apply(address, input);
            address.IsDefault = input.IsDefault && !company.Addresses.Any(a => a.IsDefault);
            company.Addresses.Add(address);
        }
        if (company.Addresses.Count > 0 && !company.Addresses.Any(a => a.IsDefault))
            company.Addresses.First().IsDefault = true;

        foreach (var input in dto.Contacts)
        {
            var contact = new CompanyContact();
            Apply(contact, input);
            contact.IsPrimary = contact.IsActive && input.IsPrimary
                && !company.Contacts.Any(c => c.IsPrimary);
            company.Contacts.Add(contact);
        }
        EnsurePrimaryContact(company.Contacts);

        _db.Companies.Add(company);
        await _db.SaveChangesAsync(ct);

        return Result<CompanyDetailsDto>.Created(ToDetails(company));
    }

    public async Task<Result<CompanyDetailsDto>> UpdateAsync(
        int id, CompanyUpdateDto dto, CancellationToken ct)
    {
        var company = await LoadCompanyAsync(id, ct);
        if (company is null)
            return Result<CompanyDetailsDto>.NotFound(CompanyMissing);

        var taxNumber = Clean(dto.TaxNumber);
        if (await TaxNumberUsedAsync(taxNumber, id, ct))
            return Result<CompanyDetailsDto>.Conflict(TaxUsed);

        Apply(company, dto, taxNumber);
        await _db.SaveChangesAsync(ct);

        return Result<CompanyDetailsDto>.Ok(ToDetails(company));
    }

    public async Task<Result<bool>> SetStatusAsync(int id, bool isActive, CancellationToken ct)
    {
        var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (company is null)
            return Result<bool>.NotFound(CompanyMissing);

        company.IsActive = isActive;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Addresses ----------
    public async Task<Result<AddressDto>> AddAddressAsync(
        int companyId, AddressInputDto dto, CancellationToken ct)
    {
        var company = await LoadCompanyAsync(companyId, ct);
        if (company is null)
            return Result<AddressDto>.NotFound(CompanyMissing);

        var address = new CompanyAddress();
        Apply(address, dto);
        address.IsDefault = dto.IsDefault || !company.Addresses.Any(a => a.IsDefault);
        if (address.IsDefault)
            foreach (var other in company.Addresses) other.IsDefault = false;

        company.Addresses.Add(address);
        await _db.SaveChangesAsync(ct);

        return Result<AddressDto>.Created(ToDto(address));
    }

    public async Task<Result<AddressDto>> UpdateAddressAsync(
        int companyId, int addressId, AddressInputDto dto, CancellationToken ct)
    {
        var addresses = await _db.CompanyAddresses
            .Where(a => a.CompanyId == companyId).ToListAsync(ct);
        var address = addresses.FirstOrDefault(a => a.Id == addressId);
        if (address is null)
            return Result<AddressDto>.NotFound(AddressMissing);

        var wasDefault = address.IsDefault;
        Apply(address, dto);
        // The default moves only by choosing another address
        address.IsDefault = wasDefault || dto.IsDefault;
        if (dto.IsDefault)
            foreach (var other in addresses.Where(a => a.Id != addressId))
                other.IsDefault = false;

        await _db.SaveChangesAsync(ct);
        return Result<AddressDto>.Ok(ToDto(address));
    }

    public async Task<Result<bool>> DeleteAddressAsync(
        int companyId, int addressId, CancellationToken ct)
    {
        var addresses = await _db.CompanyAddresses
            .Where(a => a.CompanyId == companyId)
            .OrderBy(a => a.Id).ToListAsync(ct);
        var address = addresses.FirstOrDefault(a => a.Id == addressId);
        if (address is null)
            return Result<bool>.NotFound(AddressMissing);

        _db.CompanyAddresses.Remove(address);
        var next = addresses.FirstOrDefault(a => a.Id != addressId);
        if (address.IsDefault && next is not null)
            next.IsDefault = true;

        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Contacts ----------
    public async Task<Result<ContactDto>> AddContactAsync(
        int companyId, ContactInputDto dto, CancellationToken ct)
    {
        var company = await LoadCompanyAsync(companyId, ct);
        if (company is null)
            return Result<ContactDto>.NotFound(CompanyMissing);

        var contact = new CompanyContact();
        Apply(contact, dto);
        contact.IsPrimary = contact.IsActive && dto.IsPrimary;
        if (contact.IsPrimary)
            foreach (var other in company.Contacts) other.IsPrimary = false;

        company.Contacts.Add(contact);
        EnsurePrimaryContact(company.Contacts);
        await _db.SaveChangesAsync(ct);

        return Result<ContactDto>.Created(ToDto(contact));
    }

    public async Task<Result<ContactDto>> UpdateContactAsync(
        int companyId, int contactId, ContactInputDto dto, CancellationToken ct)
    {
        var contacts = await LoadContactsAsync(companyId, ct);
        var contact = contacts.FirstOrDefault(c => c.Id == contactId);
        if (contact is null)
            return Result<ContactDto>.NotFound(ContactMissing);

        var wasPrimary = contact.IsPrimary;
        // The phone list is replaced with the one sent
        _db.CompanyContactPhones.RemoveRange(contact.Phones);
        contact.Phones = new List<CompanyContactPhone>();
        Apply(contact, dto);

        contact.IsPrimary = contact.IsActive && (wasPrimary || dto.IsPrimary);
        if (contact.IsActive && dto.IsPrimary)
            foreach (var other in contacts.Where(c => c.Id != contactId))
                other.IsPrimary = false;
        EnsurePrimaryContact(contacts);

        await _db.SaveChangesAsync(ct);
        return Result<ContactDto>.Ok(ToDto(contact));
    }

    public async Task<Result<bool>> DeactivateContactAsync(
        int companyId, int contactId, CancellationToken ct)
    {
        var contacts = await LoadContactsAsync(companyId, ct);
        var contact = contacts.FirstOrDefault(c => c.Id == contactId);
        if (contact is null)
            return Result<bool>.NotFound(ContactMissing);

        contact.IsActive = false;
        contact.IsPrimary = false;
        EnsurePrimaryContact(contacts);

        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Helpers ----------
    private Task<Company?> LoadCompanyAsync(int id, CancellationToken ct) =>
        _db.Companies
            .Include(c => c.Addresses)
            .Include(c => c.Contacts).ThenInclude(c => c.Phones)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    private Task<List<CompanyContact>> LoadContactsAsync(int companyId, CancellationToken ct) =>
        _db.CompanyContacts
            .Include(c => c.Phones)
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

    private Task<bool> TaxNumberUsedAsync(string? taxNumber, int? exceptId, CancellationToken ct) =>
        taxNumber is null
            ? Task.FromResult(false)
            : _db.Companies.AnyAsync(
                c => c.TaxNumber == taxNumber && c.Id != exceptId, ct);

    private static void EnsurePrimaryContact(ICollection<CompanyContact> contacts)
    {
        if (contacts.Any(c => c.IsPrimary)) return;
        var first = contacts.FirstOrDefault(c => c.IsActive);
        if (first is not null) first.IsPrimary = true;
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Apply(Company company, CompanyUpdateDto dto, string? taxNumber)
    {
        company.Name = dto.Name.Trim();
        company.TaxNumber = taxNumber;
        company.IsCustomer = dto.IsCustomer;
        company.IsSupplier = dto.IsSupplier;
    }

    private static void Apply(CompanyAddress address, AddressInputDto dto)
    {
        address.Address = dto.Address.Trim();
        address.City = Clean(dto.City);
        address.Notes = Clean(dto.Notes);
    }

    private static void Apply(CompanyContact contact, ContactInputDto dto)
    {
        contact.Name = dto.Name.Trim();
        contact.JobTitle = Clean(dto.JobTitle);
        contact.IsOwner = dto.IsOwner;
        contact.IsActive = dto.IsActive;
        contact.Email = Clean(dto.Email);
        contact.Notes = Clean(dto.Notes);

        var primary = dto.Phones.FirstOrDefault(p => p.IsPrimary)
            ?? dto.Phones.FirstOrDefault();
        foreach (var phone in dto.Phones)
            contact.Phones.Add(new CompanyContactPhone
            {
                PhoneNumber = phone.PhoneNumber.Trim(),
                Label = Clean(phone.Label),
                IsPrimary = phone == primary
            });
    }

    private static AddressDto ToDto(CompanyAddress a) =>
        new(a.Id, a.Address, a.City, a.Notes, a.IsDefault);

    private static ContactDto ToDto(CompanyContact c) =>
        new(c.Id, c.Name, c.JobTitle, c.IsOwner, c.IsPrimary, c.IsActive, c.Email, c.Notes,
            c.Phones.Select(p => new PhoneDto(p.Id, p.PhoneNumber, p.Label, p.IsPrimary)).ToList());

    private static CompanyDetailsDto ToDetails(Company c) =>
        new(c.Id, c.Name, c.TaxNumber, c.IsCustomer, c.IsSupplier, c.IsActive, c.CreatedAtUtc,
            c.Addresses.Select(ToDto).ToList(),
            c.Contacts.Select(ToDto).ToList());
}
