using Microsoft.EntityFrameworkCore;
using TradeManager.API.Extensions;
using TradeManager.API.Middlewares;
using TradeManager.Infrastructure;
using TradeManager.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Seed data files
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

// DbContext, JwtSettings, TokenService, RefreshTokenService
builder.Services.AddInfrastructureServices(builder.Configuration);

// Identity + JWT
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationPolicies();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply migrations first
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppIdentityDbContext>();

    await context.Database.MigrateAsync();
}

// Then seed roles and users
await IdentitySeeder.SeedAsync(
    app.Services,
    app.Configuration);

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();