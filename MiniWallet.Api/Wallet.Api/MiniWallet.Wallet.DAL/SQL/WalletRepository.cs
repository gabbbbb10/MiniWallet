using Dapper;
using Microsoft.Data.SqlClient;
using MiniWallet.Dto.Wallet;
using MiniWallet.Model.Wallet;
using MiniWallet.Utilities.SqlServer;
using MiniWallet.Wallet.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MiniWallet.Wallet.DAL.SQL
{
    public sealed class WalletRepository : IWalletRepository
    {
        private readonly SqlDatabase _database;

        public WalletRepository(SqlDatabase database)
        {
            _database = database;
        }

        public async Task EnsureForPlayerAsync(int playerId, CancellationToken cancellationToken)
        {
            await _database.ExecuteAsync(
                "dbo.Wallet_EnsureForPlayer",
                new { PlayerId = playerId },
                cancellationToken);
        }

        public async Task<IReadOnlyList<WalletBalance>> GetBalancesAsync(int playerId, CancellationToken cancellationToken)
        {
            return await _database.QueryAsync<WalletBalance>(
                "dbo.Wallet_GetBalancesByPlayerId",
                new { PlayerId = playerId },
                cancellationToken);
        }

        public async Task<IReadOnlyList<TransactionHistoryItem>> GetTransactionHistoryAsync(int playerId, long? cursor, int take, CancellationToken cancellationToken)
        {
            return await _database.QueryAsync<TransactionHistoryItem>(
                "dbo.Wallet_GetHistoryByPlayerId",
                new
                {
                    PlayerId = playerId,
                    BeforeTransactionId = cursor,
                    Take = take
                },
                cancellationToken);
        }

        public async Task<TransactionHistoryItem> PlaceBetAsync(int playerId, string currency, long amountMinorUnits, string? type, Guid idempotencyKey, CancellationToken cancellationToken)
        {
            var rows = await _database.QueryAsync<TransactionHistoryItem>(
                "dbo.WalletTransaction_PlaceBet",
                new
                {
                    PlayerId = playerId,
                    Currency = currency,
                    AmountMinorUnits = amountMinorUnits,
                    Type = type,
                    IdempotencyKey = idempotencyKey
                },
                cancellationToken);

            return rows.Single();
        }

        public async Task<BetDetails?> GetTransactionByIdAsync(long transactionId, CancellationToken cancellationToken)
        {
            var rows = await _database.QueryAsync<BetDetails>(
                "dbo.WalletTransaction_GetBetById",
                new { TransactionId = transactionId },
                cancellationToken);

            return rows.SingleOrDefault();
        }
    }
}
