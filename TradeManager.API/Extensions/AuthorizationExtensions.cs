using TradeManager.Application.Constants.Authorization;

namespace TradeManager.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationPolicies(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                PolicyNames.ManagementAccess,
                policy => policy.RequireRole(
                    RoleNames.Owner,
                    RoleNames.Admin));

            options.AddPolicy(
                PolicyNames.AllUsersAccess,
                policy => policy.RequireRole(
                    RoleNames.Owner,
                    RoleNames.Admin,
                    RoleNames.OperationsClerk));
        });

        return services;
    }
}