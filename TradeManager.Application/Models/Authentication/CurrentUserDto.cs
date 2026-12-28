namespace TradeManager.Application.Models.Authentication;

public sealed class CurrentUserDto
{
    public string Id { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public IList<string> Roles { get; set; } = [];
}