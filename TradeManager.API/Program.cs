using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.Text;
using TradeManager.API.Extensions;
using TradeManager.API.Middlewares;
using TradeManager.Application.Interfaces.Authentication;
using TradeManager.Infrastructure;
using TradeManager.Infrastructure.Identity;
using TradeManager.Infrastructure.Identity.Services;
using TradeManager.Infrastructure.Persistence;
using TradeManager.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(args);



builder.Configuration.AddJsonFile(
    "SeedData/roles.json",
    optional: false,
    reloadOnChange: false);

builder.Configuration.AddJsonFile(
    "SeedData/users.json",
    optional: false,
    reloadOnChange: false);



// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddApiBehavior();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddScoped<ITokenService, TokenService>();
//builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")));

builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


await IdentitySeeder.SeedAsync(
    app.Services,
    app.Configuration);


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    try
    {
        var context = services.GetRequiredService<AppIdentityDbContext>();

        await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger<Program>();

        logger.LogError(ex, "An error occurred while applying migrations.");
    }
}



app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
