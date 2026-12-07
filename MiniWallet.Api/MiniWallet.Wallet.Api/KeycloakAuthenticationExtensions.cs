using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MiniWallet.Wallet.Api;

public static class KeycloakAuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        var authority = configuration["Keycloak:Authority"]
            ?? throw new InvalidOperationException("Set Keycloak:Authority.");

        var audience = configuration["Keycloak:Audience"]
            ?? throw new InvalidOperationException("Set Keycloak:Audience.");

        var usersServiceSubject = configuration["Keycloak:UsersServiceSubject"]
            ?? throw new InvalidOperationException("Set Keycloak:UsersServiceSubject.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.RequireHttpsMetadata = !isDevelopment;
                options.MapInboundClaims = false;
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("ProvisionWallets", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireClaim("azp", "mini-wallet-users-service");
                policy.RequireClaim("sub", usersServiceSubject);
            });
        });

        return services;
    }
}