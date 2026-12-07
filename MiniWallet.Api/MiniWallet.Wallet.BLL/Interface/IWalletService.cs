using MiniWallet.Dto.Wallet;
using MiniWallet.Model.Wallet;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Wallet.BLL.Interface
{
    public interface IWalletService
    {
        Task EnsureForPlayerAsync(int playerId, CancellationToken cancellationToken);
        Task<IReadOnlyList<WalletBalance>> GetBalancesAsync(int playerId, CancellationToken cancellationToken);
        Task<TransactionHistory> GetTransactionHistoryAsync(GetTransactionHistoryDto request, int limit, CancellationToken cancellationToken);
        Task<TransactionHistoryItem> PlaceBetAsync(int playerId, string currency, long amountMinorUnits, string? type, Guid idempotencyKey, CancellationToken cancellationToken);
        Task<BetDetails?> GetTransactionByIdAsync(long transactionId, CancellationToken cancellationToken);
    }
}
