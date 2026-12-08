using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MiniWallet.Wallet.Api;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        var jwt = configuration.GetSection("Authentication:Jwt");

        var authority = jwt["Authority"];
        if (string.IsNullOrWhiteSpace(authority))
        {
            throw new InvalidOperationException("Set Authentication:Jwt:Authority.");
        }

        var audience = jwt["Audience"];
        if (string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("Set Authentication:Jwt:Audience.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.RequireHttpsMetadata = !isDevelopment;
                options.MapInboundClaims = false;
                options.TokenValidationParameters.RoleClaimType = "roles";
                options.MetadataAddress = jwt["MetadataAddress"];
            });

        var privilegedRoles = configuration.GetSection("Authorization:PrivilegedAccess").Get<string[]>();
        var portalRoles = configuration.GetSection("Authorization:PortalAccess").Get<string[]>();

        if (privilegedRoles is not { Length: > 0 } || portalRoles is not { Length: > 0 })
        {
            throw new InvalidOperationException("Configure roles for PrivilegedAccess and PortalAccess.");
        }

        var provisioningClientId = configuration["Authorization:ProvisioningClientId"];

        if (string.IsNullOrWhiteSpace(provisioningClientId))
        {
            throw new InvalidOperationException(
                "Set Authorization:ProvisioningClientId.");
        }

        services.AddAuthorization(options =>
        {
            options.AddPolicy("PrivilegedAccess", policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(privilegedRoles));

            options.AddPolicy("PortalAccess", policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(portalRoles));

            options.AddPolicy("ProvisionWallets", policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim("azp", provisioningClientId));


            options.AddPolicy("ReadTransaction", policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context =>
                privilegedRoles.Any(role => context.User.IsInRole(role)) ||
                (
                    context.User.HasClaim("azp", "service-account-integration") &&
                    context.User.IsInRole("wallet.transaction.read")
                )));
        });

        return services;
    }
}