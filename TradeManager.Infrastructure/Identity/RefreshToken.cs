using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Infrastructure.Identity
{
    public class RefreshToken
    {
        public Guid Id { get; internal set; } = Guid.NewGuid();

        public string UserId { get; internal set; } = null!;

        public AppUser User { get; internal set; } = null!;

        public string TokenHash { get; internal set; } = null!;

        public DateTime CreatedAtUtc { get; internal set; }

        public DateTime ExpiresAtUtc { get; internal set; }

        public DateTime? RevokedAtUtc { get; internal set; }

        public string? ReplacedByTokenHash { get; internal set; }

    }
}
