namespace TradeManager.Application.Models.Authentication;

public sealed class RefreshTokenResult
{
    public string UserId { get; set; } = null!;

    public string RefreshToken { get; set; } = null!;
}