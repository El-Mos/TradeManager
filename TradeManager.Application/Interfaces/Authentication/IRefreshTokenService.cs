using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradeManager.Application.Models.Authentication;

namespace TradeManager.Application.Interfaces.Authentication
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(string userId, CancellationToken cancellationToken = default);

        Task<RefreshTokenResult?> RotateAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);

        Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);

        Task RevokeAllAsync(
               string userId,
               CancellationToken cancellationToken = default);
    }
}
