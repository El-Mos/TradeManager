using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Infrastructure.Settings
{
    public sealed class JwtSettings
    {
        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int ExpiryMinutes { get; set; }

        public int RefreshTokenLifetimeDays { get; set; }

        public string Key { get; set; } = string.Empty;

    }
}
