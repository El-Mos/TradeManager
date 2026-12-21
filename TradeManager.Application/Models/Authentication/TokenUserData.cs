using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Application.Models.Authentication
{
    public class TokenUserData
    {
        public string UserId { get; set; }

        public string Email { get; set; }

        public string DisplayName { get; set; }
        public Guid? OrganizationId { get; init; }

        public IList<string> Roles { get; init; } = [];
    }
}
