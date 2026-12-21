using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeManager.Infrastructure.Identity
{
    public class AppUser : IdentityUser
    {

        public string DisplyName { get; set; }
        public bool IsActive { get; set; }


    }
}
