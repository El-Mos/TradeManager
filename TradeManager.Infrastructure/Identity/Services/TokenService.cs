
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TradeManager.Application.Interfaces.Authentication;
using TradeManager.Application.Models.Authentication;
using TradeManager.Infrastructure.Settings;

namespace TradeManager.Infrastructure.Identity.Services
{
    public class TokenService : ITokenService
    {

        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<string> CreateTokenAsync(TokenUserData user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserId),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.UserId),
                new(ClaimTypes.Name, user.DisplayName)
            };

            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // var key = new SymmetricSecurityKey(
            //  Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var x = _configuration["Jwt:Issuer"];
            var secret = _configuration["Jwt:Key"];
            var keyBytes = Encoding.UTF8.GetBytes(secret ?? "");

            var authKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                authKey,
                SecurityAlgorithms.HmacSha256);

/*            SecurityAlgorithms.HmacSha256);*/

             /* var token = new JwtSecurityToken(
                  issuer: _jwtSettings.Issuer,
                  audience: _jwtSettings.Audience,
                  claims: claims,
                  expires: DateTime.UtcNow.AddMinutes(
                      _jwtSettings.ExpiryMinutes),
                  signingCredentials: credentials
              );*/
            var token = new JwtSecurityToken(
      issuer: _configuration["Jwt:Issuer"],
      audience: _configuration["Jwt:Audience"],
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(
          Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"])),
      signingCredentials: credentials
  );



            


            Console.WriteLine($"Key Length: {secret?.Length ?? 0}");
            Console.WriteLine($"Key Bytes: {keyBytes.Length}");


            

            var tokenHandler = new JwtSecurityTokenHandler();

            return Task.FromResult(
                tokenHandler.WriteToken(token));
        }
    }
}

