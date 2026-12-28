
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using TradeManager.Application.Interfaces.Authentication;
using TradeManager.Application.Models.Authentication;
using TradeManager.Infrastructure.Persistence;
using TradeManager.Infrastructure.Settings;

namespace TradeManager.Infrastructure.Identity;

public sealed class RefreshTokenService : IRefreshTokenService
{
    private readonly AppIdentityDbContext _context;
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenService(
        AppIdentityDbContext context,
        IOptions<JwtSettings> jwtOptions)
    {
        _context = context;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<string> CreateAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId, cancellationToken);

        if (!userExists)
        {
            throw new InvalidOperationException(
                "Cannot create a refresh token for a non-existing user.");
        }

        var rawToken = GenerateToken();
        var now = DateTime.UtcNow;

        var refreshToken = new RefreshToken
        {
            UserId = userId,
            TokenHash = HashToken(rawToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(
                _jwtSettings.RefreshTokenLifetimeDays)
        };

        _context.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync(cancellationToken);

        return rawToken;
    }

    public async Task<RefreshTokenResult?> RotateAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var tokenHash = HashToken(refreshToken);
        var now = DateTime.UtcNow;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable,
                cancellationToken);

        var storedToken = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(
                t => t.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null)
            return null;

        // Detect refresh token reuse
        if (storedToken.RevokedAtUtc is not null)
        {
            if (storedToken.ReplacedByTokenHash is not null)
            {
                var activeTokens = await _context.RefreshTokens
                    .Where(t =>
                        t.UserId == storedToken.UserId &&
                        t.RevokedAtUtc == null)
                    .ToListAsync(cancellationToken);

                foreach (var token in activeTokens)
                    token.RevokedAtUtc = now;

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }

            return null;
        }

        if (storedToken.ExpiresAtUtc <= now)
            return null;

        var user = storedToken.User;

        if (!user.IsActive)
        {
            storedToken.RevokedAtUtc = now;

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return null;
        }

        var newRawToken = GenerateToken();
        var newTokenHash = HashToken(newRawToken);

        storedToken.RevokedAtUtc = now;
        storedToken.ReplacedByTokenHash = newTokenHash;

        var replacement = new RefreshToken
        {
            UserId = storedToken.UserId,
            TokenHash = newTokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(
                _jwtSettings.RefreshTokenLifetimeDays)
        };

        _context.RefreshTokens.Add(replacement);

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new RefreshTokenResult
        {
            UserId = storedToken.UserId,
            RefreshToken = newRawToken
        };
    }

    public async Task RevokeAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var tokenHash = HashToken(refreshToken);

        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(
                t => t.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null || storedToken.RevokedAtUtc is not null)
            return;

        storedToken.RevokedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var activeTokens = await _context.RefreshTokens
            .Where(t =>
                t.UserId == userId &&
                t.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
