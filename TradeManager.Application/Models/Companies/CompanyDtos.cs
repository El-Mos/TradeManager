using System.ComponentModel.DataAnnotations;

namespace TradeManager.Application.Models.Companies;

// ---------- Requests ----------
public class CompanySpecParams : Common.PagingParams
{
    public bool? IsCustomer { get; set; }
    public bool? IsSupplier { get; set; }
    public bool? IsActive { get; set; }
}

public class CompanyUpdateDto : IValidatableObject
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? TaxNumber { get; set; }

    public bool IsCustomer { get; set; }
    public bool IsSupplier { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!IsCustomer && !IsSupplier)
            yield return new ValidationResult("الشركة لازم تكون عميل أو مورد.");
    }
}

public class CompanyCreateDto : CompanyUpdateDto
{
    public List<AddressInputDto> Addresses { get; set; } = new();
    public List<ContactInputDto> Contacts { get; set; } = new();
}

public class CompanyStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}

public class AddressInputDto
{
    [Required, MaxLength(500)]
    public string Address { get; set; } = null!;

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public bool IsDefault { get; set; }
}

public class PhoneInputDto
{
    [Required, MaxLength(30)]
    public string PhoneNumber { get; set; } = null!;

    [MaxLength(30)]
    public string? Label { get; set; }

    public bool IsPrimary { get; set; }
}

public class ContactInputDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(100)]
    public string? JobTitle { get; set; }

    public bool IsOwner { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; } = true;

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public List<PhoneInputDto> Phones { get; set; } = new();
}

// ---------- Responses ----------
public record CompanyListItemDto(
    int Id, string Name, string? TaxNumber,
    bool IsCustomer, bool IsSupplier, bool IsActive);

public record CompanyDetailsDto(
    int Id, string Name, string? TaxNumber,
    bool IsCustomer, bool IsSupplier, bool IsActive, DateTime CreatedAtUtc,
    List<AddressDto> Addresses, List<ContactDto> Contacts);

public record AddressDto(
    int Id, string Address, string? City, string? Notes, bool IsDefault);

public record PhoneDto(int Id, string PhoneNumber, string? Label, bool IsPrimary);

public record ContactDto(
    int Id, string Name, string? JobTitle, bool IsOwner, bool IsPrimary,
    bool IsActive, string? Email, string? Notes, List<PhoneDto> Phones);
