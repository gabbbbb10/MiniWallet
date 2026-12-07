using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Dto.Wallet
{
    public class GetPlayerIdRequest
    {
        public int playerId { get; set; }
        public string? displayName { get; set; }
    }
    public class GetTransactionHistoryDto : GetPlayerIdRequest
    {   
        public long cursor { get; set; }
    }
    public sealed class SubmitTransactionRequest : GetPlayerIdRequest
    {
        public string? type { get; set; }
        public string? currency { get; set; }
        public string? amount { get; set; }
    }

    public sealed class GetTransactionRequest
    {
        public string? transactionId { get; set; }
    }

    public sealed class BetDetails : GetPlayerIdRequest
    {
        public string transactionId { get; set; } = string.Empty;
        public string type { get; set; } = string.Empty;
        public string currency { get; set; } = string.Empty;
        public string amountMinorUnits { get; set; } = string.Empty;
    }
}
