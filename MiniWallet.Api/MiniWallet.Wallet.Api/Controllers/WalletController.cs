using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniWallet.Dto.Users;
using MiniWallet.Dto.Wallet;
using MiniWallet.Wallet.BLL.Interface;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniWallet.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly int _transactionHistoryPageSize;
    private readonly IValidator<SubmitTransactionRequest> _transactionValidator;
    private readonly IValidator<GetTransactionHistoryDto> _transactionHistoryValidator;

    public WalletController(IWalletService walletService, IHttpClientFactory httpClientFactory, IConfiguration configuration, 
        IValidator<SubmitTransactionRequest> transactionValidator, IValidator<GetTransactionHistoryDto> transactionHistoryValidator)
    {
        _walletService = walletService;
        _httpClientFactory = httpClientFactory;
        _transactionHistoryPageSize = configuration.GetValue<int>("TransactionHistory:PageSize");
        _transactionValidator = transactionValidator;
        _transactionHistoryValidator = transactionHistoryValidator;
    }

    [HttpPost]
    [Route("getMyBalances")]
    public async Task<IActionResult> GetMyBalancesAsync(GetPlayerIdRequest request, CancellationToken cancellationToken)
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers["Authorization"].ToString(), out var authorization) ||
            !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(authorization.Parameter))
        {
            return Unauthorized();
        }

        var playerId = request.playerId;

        using var client = _httpClientFactory.CreateClient("UsersApi");
        using var requestApi = new HttpRequestMessage(HttpMethod.Post, "/api/users/getByIdAsync");

        requestApi.Headers.Authorization = authorization;
        requestApi.Content = JsonContent.Create(new { playerId });

        try
        {

            using var response = await client.SendAsync(requestApi, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound(new { error = "Create your player profile first." });

            if (!response.IsSuccessStatusCode)
                return StatusCode(502, new { error = "Users API could not resolve the player." });

            var profile = await response.Content.ReadFromJsonAsync<UserProfileResponseDto>(cancellationToken: cancellationToken);

            if (profile is null || profile.playerId <= 0)
                return StatusCode(502, new { error = "Users API returned an invalid player profile." });

            var balances = await _walletService.GetBalancesAsync(profile.playerId, cancellationToken);

            return Ok(balances);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { error = "Users API is unavailable." });
        }
    }

    //[Authorize(Policy = "Admin")]
    [HttpPost]
    [Route("getTransactionHistoryByPlayerId")]
    public async Task<IActionResult> GetTransactionHistoryByPlayerIdAsync([FromBody] GetTransactionHistoryDto request, CancellationToken cancellationToken = default)
    {
        var validation = await _transactionHistoryValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            foreach (var failure in validation.Errors)
                ModelState.AddModelError(failure.PropertyName, failure.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        //if (request.cursor is <= 0)
        //    return BadRequest(new { error = "Cursor must be greater than zero." });

        var history = await _walletService.GetTransactionHistoryAsync(request, _transactionHistoryPageSize, cancellationToken);

        return Ok(history);
    }

    //[Authorize(Policy = "VerifiedPlayer")]
    [HttpPost]
    [Route("submitTransaction")]
    public async Task<IActionResult> SubmitTransactionAsync([FromBody] SubmitTransactionRequest request, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken cancellationToken)
    {
        var validation = await _transactionValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            foreach (var failure in validation.Errors)
                ModelState.AddModelError(failure.PropertyName, failure.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var currency = request.currency!.Trim().ToUpperInvariant();
        var amountMinorUnits = long.Parse(request.amount!, NumberStyles.None, CultureInfo.InvariantCulture);

        if (!Guid.TryParse(idempotencyKey, out var key) || key == Guid.Empty)
            return BadRequest(new { error = "Idempotency-Key must be a non-empty GUID." });

        try
        {
            var transaction = await _walletService.PlaceBetAsync(request.playerId, currency, amountMinorUnits, request.type, key, cancellationToken);

            return Ok(transaction);
        }
        catch (SqlException ex) when (ex.Number == 50002)
        {
            return NotFound(new { error = "Wallet not found." });
        }
        catch (SqlException ex) when (ex.Number == 50003)
        {
            return Conflict(new { error = "Insufficient balance." });
        }
        catch (SqlException ex) when (ex.Number == 50004)
        {
            return Conflict(new
            {
                error = "This idempotency key was already used with a different stake."
            });
        }
    }
    //[Authorize(Policy = "Admin")]
    [HttpPost]
    [Route("getTransaction")]
    public async Task<IActionResult> GetTransactionAsync([FromBody] GetTransactionRequest request, CancellationToken cancellationToken)
    {
        if (!long.TryParse(request.transactionId, NumberStyles.None, CultureInfo.InvariantCulture, out var transactionId) || transactionId <= 0)
        {
            return BadRequest(new { error = "Bet ID must be a positive whole number." });
        }

        var bet = await _walletService.GetTransactionByIdAsync(transactionId, cancellationToken);

        return bet is null
            ? NotFound(new { error = "Bet not found." })
            : Ok(bet);
    }

    private IActionResult InvalidPlayerProfileResponse() => StatusCode(StatusCodes.Status502BadGateway, new { error = "Users API returned an invalid player profile." });
}