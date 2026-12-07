using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniWallet.Wallet.BLL.Interface;

namespace MiniWallet.Wallet.Api.Controllers;

[ApiController]
[Route("internal/wallets/players")]
[Authorize(Policy = "ProvisionWallets")]
public sealed class InternalWalletsController : ControllerBase
{
    private readonly IWalletService _walletService;

    public InternalWalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpPut("{playerId:int:min(1)}")]
    public async Task<IActionResult> EnsureAsync(int playerId, CancellationToken cancellationToken)
    {
        await _walletService.EnsureForPlayerAsync(playerId, cancellationToken);
        return NoContent();
    }
}