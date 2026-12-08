using MiniWallet.Model.Users;

namespace MiniWallet.Users.DAL.Interface;

public interface IPlayerProfileRepository
{
    Task<PlayerProfile> GetOrCreateAsync(string issuer, string subject, string displayName, CancellationToken cancellationToken = default);
    Task<PlayerProfile?> GetByIdentityAsync(string issuer, string subject, CancellationToken cancellationToken = default);
    Task<PlayerProfile?> UpdateDisplayNameAsync(string issuer, string subject, string displayName, CancellationToken cancellationToken = default);
    Task<PlayerProfile?> GetByIdAsync(int playerId, CancellationToken cancellationToken = default);
    Task<PlayerProfile?> UpdateDisplayNameByIdAsync(int playerId, string displayName, CancellationToken cancellationToken = default);
    Task<PlayerProfile?> GetProfileByDisplayNameAsync(string displayName, CancellationToken cancellationToken = default);
}
