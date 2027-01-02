
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradeManager.Application.Interfaces.Authentication;
using TradeManager.Infrastructure.Identity;
using TradeManager.Infrastructure.Identity.Services;
using TradeManager.Infrastructure.Persistence;
using TradeManager.Infrastructure.Settings;

namespace TradeManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("IdentityConnection")));

        // JWT Settings
        services.Configure<JwtSettings>(
            configuration.GetSection("Jwt"));

        // Authentication Services
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<TradeManager.Application.Interfaces.Companies.ICompanyService,
            TradeManager.Infrastructure.Services.CompanyService>();

        services.AddScoped<TradeManager.Application.Interfaces.Catalog.ICatalogService,
            TradeManager.Infrastructure.Services.CatalogService>();
        services.AddScoped<TradeManager.Application.Interfaces.Orders.IOrderService,
            TradeManager.Infrastructure.Services.OrderService>();

        services.AddScoped<TradeManager.Application.Interfaces.Prices.IPriceService,
            TradeManager.Infrastructure.Services.PriceService>();
        services.AddScoped<TradeManager.Application.Interfaces.Invoices.IInvoiceService,
            TradeManager.Infrastructure.Services.InvoiceService>();

        return services;
    }
}
