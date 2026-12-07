using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Model.Wallet
{
    public sealed record WalletBalance(string Currency, long BalanceMinorUnits);
}
