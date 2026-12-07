using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Model.Wallet
{
    public sealed class TransactionHistory
    {
        public IReadOnlyList<TransactionHistoryItem> Items { get; }
        public string? NextCursor { get; }

        public TransactionHistory(IReadOnlyList<TransactionHistoryItem> items, string? nextCursor)
        {
            Items = items;
            NextCursor = nextCursor;
        }
    }
    public sealed class TransactionHistoryItem
    {
        public long TransactionId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public long AmountMinorUnits { get; set; }
    }
}
