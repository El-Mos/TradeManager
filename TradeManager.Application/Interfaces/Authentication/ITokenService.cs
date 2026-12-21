using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using TradeManager.Application.Models.Authentication;
namespace TradeManager.Application.Interfaces.Authentication
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(TokenUserData user);
    }
}
