using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Application.Interfaces.Authentication
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(string userId, CancellationToken cancellationToken = default);

        Task<string?> RotateAsync(string refreshToken,CancellationToken cancellationToken = default);

        Task RevokeAsync( string refreshToken,CancellationToken cancellationToken = default);
    }
}
