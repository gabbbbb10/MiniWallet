using MiniWallet.Model.Users;
using MiniWallet.Users.BLL.Interface;
using MiniWallet.Users.DAL;
using MiniWallet.Users.DAL.Interface;

namespace MiniWallet.Users.Bll;

public sealed class PlayerProfileService : IPlayerProfileService
{
    private readonly IPlayerProfileRepository _repository;
    private readonly IWalletProvisioningClient _walletProvisioningClient;

    public PlayerProfileService(IPlayerProfileRepository repository, IWalletProvisioningClient walletProvisioningClient)
    {
        _repository = repository;
        _walletProvisioningClient = walletProvisioningClient;
    }

    public async Task<PlayerProfile> CreateProfileAsync(string issuer, string subject, string? displayName, bool provisionWallet, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512)
            throw new ArgumentException("Invalid issuer.", nameof(issuer));

        if (string.IsNullOrWhiteSpace(subject) || subject.Length > 255)
            throw new ArgumentException("Invalid subject.", nameof(subject));

        var name = displayName?.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 100)
            throw new ArgumentException("Display name must contain 1 to 100 characters.", nameof(displayName));


        var profile = await _repository.GetOrCreateAsync(issuer, subject, name, cancellationToken);

        if (provisionWallet)
        {
            await _walletProvisioningClient.EnsureForPlayerAsync(profile.PlayerId, cancellationToken);
        }

        return profile;
    }

    public Task<PlayerProfile?> GetByIdentityAsync(string issuer, string subject, CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdentityAsync(issuer, subject, cancellationToken);
    }

    public Task<PlayerProfile?> UpdateDisplayNameAsync(string issuer, string subject, string displayName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issuer) || issuer.Length > 512)
            throw new ArgumentException("Invalid issuer.", nameof(issuer));

        if (string.IsNullOrWhiteSpace(subject) || subject.Length > 255)
            throw new ArgumentException("Invalid subject.", nameof(subject));

        var name = displayName?.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 100)
            throw new ArgumentException("Display name must contain 1 to 100 characters.", nameof(displayName));

        return _repository.UpdateDisplayNameAsync(issuer, subject, name, cancellationToken);
    }

    public Task<PlayerProfile?> GetByIdAsync(int playerId, CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(playerId, cancellationToken);
    }

    public Task<PlayerProfile?> GetProfileByDisplayNameAsync(string displayName, CancellationToken cancellationToken = default)
    {
        return _repository.GetProfileByDisplayNameAsync(displayName, cancellationToken);
    }

    public Task<PlayerProfile?> UpdateDisplayNameByIdAsync(int playerId, string displayName, CancellationToken cancellationToken = default)
    {
        var name = displayName?.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 100)
            throw new ArgumentException("Display name must contain 1 to 100 characters.", nameof(displayName));

        return _repository.UpdateDisplayNameByIdAsync(playerId, name, cancellationToken);
    }


}