using System;
using System.Collections.Generic;
using System.Text;

namespace MiniWallet.Dto.Users
{
    //Request
    public class UserProfileRequestDto
    {
        public int playerId { get; set; }
        public string? displayName { get; set; }
    }

}
