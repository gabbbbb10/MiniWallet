using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Dto.Wallet
{
    public sealed class GetTransactionHistoryDto
    {
        public int playerId { get; set; }
        public long cursor { get; set; }
    }
    public sealed class SubmitTransactionRequest
    {
        public string? type { get; set; }
        public string? currency { get; set; }
        public string? amount { get; set; }
    }
}
