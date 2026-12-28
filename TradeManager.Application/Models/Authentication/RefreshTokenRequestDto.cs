using System.ComponentModel.DataAnnotations;

namespace TradeManager.Application.Models.Authentication;

public sealed class RefreshTokenRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}