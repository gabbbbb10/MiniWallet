using MiniWallet.Model.Users;
using MiniWallet.Users.DAL.Interface;
using MiniWallet.Utilities.SqlServer;

namespace MiniWallet.Users.DAL.SQL;

public sealed class PlayerProfileRepository : IPlayerProfileRepository
{
    private readonly SqlDatabase _database;

    public PlayerProfileRepository(SqlDatabase database)
    {
        _database = database;
    }

    public Task<PlayerProfile> GetOrCreateAsync(string issuer, string subject, string displayName, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleAsync<PlayerProfile>(
            "dbo.PlayerProfile_GetOrCreate",
            new { Issuer = issuer, Subject = subject, DisplayName = displayName },
            cancellationToken);
    }

    public Task<PlayerProfile?> GetByIdentityAsync(string issuer, string subject, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleOrDefaultAsync<PlayerProfile>(
            "dbo.PlayerProfile_GetByIdentity",
            new { Issuer = issuer, Subject = subject },
            cancellationToken);
    }

    public Task<PlayerProfile?> UpdateDisplayNameAsync(string issuer, string subject, string displayName, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleOrDefaultAsync<PlayerProfile>(
            "dbo.PlayerProfile_UpdateDisplayName",
            new { Issuer = issuer, Subject = subject, DisplayName = displayName },
            cancellationToken);
    }

    public Task<PlayerProfile?> GetByIdAsync(int playerId, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleOrDefaultAsync<PlayerProfile>(
            "dbo.PlayerProfile_GetById",
            new { PlayerId = playerId },
            cancellationToken);
    }

    public Task<PlayerProfile?> GetProfileByDisplayNameAsync(string displayName, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleOrDefaultAsync<PlayerProfile>(
            "dbo.PlayerProfile_GetByDisplayName",
            new { DisplayName = displayName },
            cancellationToken);
    }

    public Task<PlayerProfile?> UpdateDisplayNameByIdAsync(int playerId, string displayName, CancellationToken cancellationToken = default)
    {
        return _database.QuerySingleOrDefaultAsync<PlayerProfile>(
            "dbo.PlayerProfile_UpdateDisplayNameById",
            new { PlayerId = playerId, DisplayName = displayName },
            cancellationToken);
    }
}