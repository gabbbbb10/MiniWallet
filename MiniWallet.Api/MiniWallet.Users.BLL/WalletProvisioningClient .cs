using Microsoft.Extensions.Configuration;
using MiniWallet.Users.BLL.Interface;
using System.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniWallet.Users.Api.Clients;

public sealed class WalletProvisioningClient : IWalletProvisioningClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public WalletProvisioningClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task EnsureForPlayerAsync(int playerId, CancellationToken cancellationToken)
    {
        var tokenUrl = _configuration["Wallet:TokenUrl"] ?? throw new InvalidOperationException("Set Wallet:TokenUrl.");

        var clientId = _configuration["Wallet:ClientId"] ?? throw new InvalidOperationException("Set Wallet:ClientId.");

        var clientSecret = _configuration["Wallet:ClientSecret"] ?? throw new InvalidOperationException("Set Wallet:ClientSecret.");

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret
        });

        using var tokenResponse = await _httpClient.PostAsync(tokenUrl, form, cancellationToken);

        tokenResponse.EnsureSuccessStatusCode();

        var token = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);

        var accessToken = token?.AccessToken;
     
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new HttpRequestException("Keycloak did not return an access token.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Put, $"/internal/wallets/players/{playerId}");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.NoContent)
        {
            var authenticationChallenge = response.Headers.WwwAuthenticate.ToString();
            throw new HttpRequestException(
                $"Expected Wallet API to return 204, but got {(int)response.StatusCode}.",
                inner: null,
                statusCode: response.StatusCode);
        }
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}