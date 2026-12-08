using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace MiniWallet.Wallet.Api.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection AddOAuth2OpenApi(this IServiceCollection services, IConfiguration configuration)
    {
        const string schemeName = "OAuth2";

        var oauth = configuration.GetSection("Authentication:Swagger");

        var authorizationUrl = new Uri(oauth["AuthorizationUrl"]
                ?? throw new InvalidOperationException(
                    "Set Authentication:Swagger:AuthorizationUrl."),
            UriKind.Absolute);

        var tokenUrl = new Uri(oauth["TokenUrl"]
                ?? throw new InvalidOperationException(
                    "Set Authentication:Swagger:TokenUrl."),
            UriKind.Absolute);

        var scopes = oauth.GetSection("Scopes").Get<Dictionary<string, string>>()
            ?? new Dictionary<string, string> { ["openid"] = "Sign in" };

        return services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??=
                    new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes[schemeName] =
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OAuth2,
                        Flows = new OpenApiOAuthFlows
                        {
                            AuthorizationCode = new OpenApiOAuthFlow
                            {
                                AuthorizationUrl = authorizationUrl,
                                TokenUrl = tokenUrl,
                                Scopes = scopes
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
                    [new OpenApiSecuritySchemeReference(schemeName, context.Document)] =
                        scopes.Keys.ToList()
                });

                return Task.CompletedTask;
            });
        });
    }
}