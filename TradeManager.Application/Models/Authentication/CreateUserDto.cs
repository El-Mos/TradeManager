using System.ComponentModel.DataAnnotations;

namespace TradeManager.Application.Models.Authentication;

public sealed class CreateUserDto
{
    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = null!;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;

    [Required]
    public string Role { get; set; } = null!;
}