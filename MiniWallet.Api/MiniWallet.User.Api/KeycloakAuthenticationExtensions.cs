using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MiniWallet.Users.Api;

public static class KeycloakAuthenticationExtensions
{
    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        var authority = configuration["Keycloak:Authority"] ?? throw new InvalidOperationException("Set Keycloak:Authority.");

        var audience = configuration["Keycloak:Audience"] ?? throw new InvalidOperationException("Set Keycloak:Audience.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.RequireHttpsMetadata = !isDevelopment;
                options.MapInboundClaims = false;
            });

        services.AddAuthorization();

        return services;
    }
}