using Microsoft.AspNetCore.Identity;
using TradeManager.Infrastructure.Identity;

namespace TradeManager.API.Extensions;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<AppUser>>();

        // Seed Roles
        var roles = configuration
            .GetSection("Roles")
            .Get<string[]>() ?? [];

        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create role {role}: " +
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }
        }

        // Seed Users
        var users = configuration
            .GetSection("Users")
            .Get<SeedUser[]>() ?? [];

        foreach (var seedUser in users)
        {
            var user = await userManager.FindByEmailAsync(
                seedUser.Email);

            if (user is null)
            {
                var password = configuration[
                    seedUser.PasswordSecretName];

                if (string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException(
                        $"Password is missing for user: {seedUser.Email}");
                }

                user = new AppUser
                {
                    UserName = seedUser.Email,
                    Email = seedUser.Email,
                    DisplayName = seedUser.DisplayName,
                    IsActive = seedUser.IsActive
                };

                var createResult = await userManager.CreateAsync(
                    user,
                    password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create user {seedUser.Email}: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            // Assign Role
            if (!await roleManager.RoleExistsAsync(seedUser.Role))
            {
                throw new InvalidOperationException(
                    $"Role {seedUser.Role} does not exist.");
            }

            var userRoles = await userManager.GetRolesAsync(user);

            if (!userRoles.Contains(seedUser.Role))
            {
                var addRoleResult = await userManager.AddToRoleAsync(
                    user,
                    seedUser.Role);

                if (!addRoleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to assign role {seedUser.Role} to {seedUser.Email}: " +
                        string.Join(", ",
                            addRoleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private sealed class SeedUser
    {
        public string DisplayName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Role { get; set; } = null!;

        public bool IsActive { get; set; }

        public string PasswordSecretName { get; set; } = null!;
    }
}