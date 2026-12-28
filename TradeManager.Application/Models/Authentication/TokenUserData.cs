using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Application.Models.Authentication
{
    public class TokenUserData
    {
        public required string UserId { get; init; }

        public required string Email { get; init; }

        public required string DisplayName { get; init; }

        public IList<string> Roles { get; init; } = [];
    }
}
