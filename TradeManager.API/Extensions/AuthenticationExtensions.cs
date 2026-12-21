using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TradeManager.Infrastructure.Identity;

namespace TradeManager.API.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            var jwtSection = configuration.GetSection("Jwt");

            var issuer = jwtSection["Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is missing.");

            var audience = jwtSection["Audience"]
                ?? throw new InvalidOperationException("JWT Audience is missing.");

            var signingKey = configuration["Jwt:SigningKey"]
                ?? throw new InvalidOperationException("JWT SigningKey is missing.");

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidIssuer = issuer,

                            ValidateAudience = true,
                            ValidAudience = audience,

                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(signingKey)),
                            
                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.FromSeconds(30), // مده التسامح بعد ما التوكن يخلص

                            
                        };
                });

            services.AddIdentity<AppUser, IdentityRole>(options => // لاضافات الجداول ويمكن نحط قيود علي الادخال
            {

                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;


                options.User.RequireUniqueEmail = true;


                options.Lockout.MaxFailedAccessAttempts = 5;      // عدد محاولات تسجيل الدخول الفاشلة قبل الإغلاق
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // مدة قفل الحساب بعد المحاولات الفاشلة


            });

            return services;

        }
    }
}
