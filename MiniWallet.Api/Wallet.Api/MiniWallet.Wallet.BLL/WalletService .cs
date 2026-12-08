using MiniWallet.Dto.Wallet;
using MiniWallet.Model.Wallet;
using MiniWallet.Wallet.BLL.Interface;
using MiniWallet.Wallet.DAL.Interface;
using MiniWallet.Wallet.DAL.SQL;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Wallet.BLL
{
    public sealed class WalletService : IWalletService
    {
        private readonly IWalletRepository _repository;

        public WalletService(IWalletRepository repository)
        {
            _repository = repository;
        }

        public Task EnsureForPlayerAsync(int playerId, CancellationToken cancellationToken)
        {
            return _repository.EnsureForPlayerAsync(playerId, cancellationToken);
        }

        public Task<IReadOnlyList<WalletBalance>> GetBalancesAsync(int playerId, CancellationToken cancellationToken)
        {
            return _repository.GetBalancesAsync(playerId, cancellationToken);
        }
        public async Task<TransactionHistory> GetTransactionHistoryAsync(GetTransactionHistoryDto request, int limit, CancellationToken cancellationToken)
        {
            var rows = await _repository.GetTransactionHistoryAsync(request.playerId, request.cursor, limit + 1, cancellationToken);

            var items = rows.Take(limit).ToArray();
            var nextCursor = rows.Count > limit
                ? items[^1].TransactionId.ToString(
                    System.Globalization.CultureInfo.InvariantCulture)
                : null;

            return new TransactionHistory(items, nextCursor);
        }

        public Task<TransactionHistoryItem> PlaceBetAsync(int playerId, string currency, long amountMinorUnits, string? type, Guid idempotencyKey, CancellationToken cancellationToken)
        {
            return _repository.PlaceBetAsync(playerId, currency, amountMinorUnits, type, idempotencyKey, cancellationToken);
        }

        public Task<BetDetails?> GetTransactionByIdAsync(long transactionId, CancellationToken cancellationToken)
        {
            return _repository.GetTransactionByIdAsync(transactionId, cancellationToken);
        }
    }
}
