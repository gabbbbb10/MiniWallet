using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace MiniWallet.Users.Api.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection AddKeycloakOpenApi(this IServiceCollection services, IConfiguration configuration)
    {
        const string swaggerScheme = "Keycloak";

        var browserAuthority = (
            configuration["Keycloak:PublicAuthority"]
            ?? configuration["Keycloak:Authority"]
            ?? throw new InvalidOperationException("Set Keycloak:Authority.")
        ).TrimEnd('/');

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??=
                    new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes[swaggerScheme] =
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OAuth2,
                        Flows = new OpenApiOAuthFlows
                        {
                            AuthorizationCode = new OpenApiOAuthFlow
                            {
                                AuthorizationUrl = new Uri(
                                    $"{browserAuthority}/protocol/openid-connect/auth"),
                                TokenUrl = new Uri(
                                    $"{browserAuthority}/protocol/openid-connect/token"),
                                Scopes = new Dictionary<string, string>
                                {
                                    ["openid"] = "Sign in with Keycloak"
                                }
                            }
                        }
                    };

                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, _) =>
            {
                var metadata = context.Description.ActionDescriptor.EndpointMetadata;

                if (metadata.OfType<IAllowAnonymous>().Any() ||
                    !metadata.OfType<IAuthorizeData>().Any())
                {
                    return Task.CompletedTask;
                }

                operation.Security ??= new List<OpenApiSecurityRequirement>();
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(swaggerScheme, context.Document)] =
                        new List<string> { "openid" }
                });

                return Task.CompletedTask;
            });
        });

        return services;
    }
}