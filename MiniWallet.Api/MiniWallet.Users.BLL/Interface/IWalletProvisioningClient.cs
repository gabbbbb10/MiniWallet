using System.Threading;
using System.Threading.Tasks;

namespace MiniWallet.Users.BLL.Interface;

public interface IWalletProvisioningClient
{
    Task EnsureForPlayerAsync(int playerId, CancellationToken cancellationToken);
}