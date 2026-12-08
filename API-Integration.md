# Mini Wallet API Integration

This guide shows how an ASP.NET Core API obtains a Keycloak access token and calls the Mini Wallet API automatically. The integration test exposes one operation, `POST /api/wallet/getTransaction`. It looks up one approved transaction by ID.

## 1. Configure the calling API

Add these settings to the **integrating API’s** `appsettings.Development.json`. These localhost URLs assume both services are reachable from that API’s host. Use the operator’s URLs in a shared environment.

```json
{
  "MiniWallet": {
    "TokenUrl": "http://localhost:8080/realms/Mini-Wallet/protocol/openid-connect/token",
    "BaseUrl": "https://localhost:7041",
    "ClientId": "service-account-integration"
  }
}
```

| Setting | Value |
| --- | --- |
| Client secret | To be provided |
| OAuth grant type | `client_credentials` |
| Expected Wallet API audience | `mini-wallet-wallet-api` |
| Required role | `wallet.transaction.read` |
| Example transaction ID | `10006`. Use the approved ID supplied for your environment. |

Inject the provided secret as `MiniWallet__ClientSecret` through your deployment’s secret configuration. For local development, use ASP.NET Core User Secrets with the key `MiniWallet:ClientSecret`. Keep the secret server-side. If running the calling API in Docker, use addresses reachable from that container. If the local Wallet port is published as HTTP, use the matching HTTP URL.

## 2. Get a token and call Wallet

Use this snippet inside your existing authorized action or service method. It assumes `httpClient` and `configuration` are injected and `transactionId` is a string, such as `"10006"`.

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

// Inside your existing action or service method.
var settings = configuration.GetSection("MiniWallet");

using var form = new FormUrlEncodedContent(new Dictionary<string, string>
{
    ["grant_type"] = "client_credentials",
    ["client_id"] = settings["ClientId"]!,
    ["client_secret"] = settings["ClientSecret"]!
});

using var tokenResponse = await httpClient.PostAsync(
    settings["TokenUrl"]!, form, cancellationToken);

var token = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>(
    cancellationToken: cancellationToken);
var accessToken = token.GetProperty("access_token").GetString()!;

var walletUrl = new Uri(new Uri(settings["BaseUrl"]!), "/api/wallet/getTransaction");
using var request = new HttpRequestMessage(HttpMethod.Post, walletUrl);
request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
request.Content = JsonContent.Create(new { transactionId });

using var response = await httpClient.SendAsync(request, cancellationToken);
var transaction = await response.Content.ReadFromJsonAsync<JsonElement>(
    cancellationToken: cancellationToken);
```

The example requests a new token per lookup. In an ASP.NET Core controller, use `return Ok(transaction);` to return the lookup result after a successful call. Apply your application’s existing upstream error handling around these calls.

## Troubleshooting

| Result | Check |
| --- | --- |
| Keycloak rejects the token request | Verify the token URL, client ID, current secret, and enabled Client Credentials grant. |
| Wallet returns `401` | Check the access token’s issuer, audience, and expiry against the Wallet API configuration. |
| Wallet returns `403` | Verify the client is authorized for the lookup, the top-level `roles` claim contains `wallet.transaction.read`, and the transaction is within its allowed access. |
| Wallet returns `400` or `415` | Send a flat JSON object with a string `transactionId` and `Content-Type: application/json`. |
| HTTPS fails locally | Verify the URL scheme and port, and trust the local development certificate on the machine running the calling API. |
