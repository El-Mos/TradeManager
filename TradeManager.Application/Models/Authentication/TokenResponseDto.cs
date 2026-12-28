namespace TradeManager.Application.Models.Authentication;

public sealed class TokenResponseDto
{
    public string AccessToken { get; set; } = null!;

    public string RefreshToken { get; set; } = null!;
}