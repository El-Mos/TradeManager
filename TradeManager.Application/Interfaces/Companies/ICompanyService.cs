using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Companies;

namespace TradeManager.Application.Interfaces.Companies;

public interface ICompanyService
{
    Task<Pagination<CompanyListItemDto>> ListAsync(CompanySpecParams parameters, CancellationToken ct);
    Task<Result<CompanyDetailsDto>> GetAsync(int id, CancellationToken ct);
    Task<Result<CompanyDetailsDto>> CreateAsync(CompanyCreateDto dto, CancellationToken ct);
    Task<Result<CompanyDetailsDto>> UpdateAsync(int id, CompanyUpdateDto dto, CancellationToken ct);
    Task<Result<bool>> SetStatusAsync(int id, bool isActive, CancellationToken ct);

    Task<Result<AddressDto>> AddAddressAsync(int companyId, AddressInputDto dto, CancellationToken ct);
    Task<Result<AddressDto>> UpdateAddressAsync(int companyId, int addressId, AddressInputDto dto, CancellationToken ct);
    Task<Result<bool>> DeleteAddressAsync(int companyId, int addressId, CancellationToken ct);

    Task<Result<ContactDto>> AddContactAsync(int companyId, ContactInputDto dto, CancellationToken ct);
    Task<Result<ContactDto>> UpdateContactAsync(int companyId, int contactId, ContactInputDto dto, CancellationToken ct);
    Task<Result<bool>> DeactivateContactAsync(int companyId, int contactId, CancellationToken ct);
}
