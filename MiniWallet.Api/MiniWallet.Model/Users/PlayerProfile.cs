using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Model.Users
{
    public sealed record PlayerProfile(int PlayerId, string DisplayName);
}
