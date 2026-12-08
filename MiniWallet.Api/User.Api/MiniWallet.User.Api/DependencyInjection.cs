using FluentValidation;
using MiniWallet.Dto.Users;
using MiniWallet.Users.Api.Clients;
using MiniWallet.Users.Bll;
using MiniWallet.Users.BLL.Interface;
using MiniWallet.Users.DAL;
using MiniWallet.Users.DAL.Interface;
using MiniWallet.Users.DAL.SQL;
using MiniWallet.Utilities.SqlServer;

namespace MiniWallet.Users.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("UsersDb")
            ?? throw new InvalidOperationException("Connection string 'UsersDb' is missing.");

        var walletBaseUrl = configuration["Wallet:BaseUrl"]
            ?? throw new InvalidOperationException("Set Wallet:BaseUrl.");

        services.AddHttpClient<IWalletProvisioningClient, WalletProvisioningClient>(client => client.BaseAddress = new Uri(walletBaseUrl));

        services.AddSingleton(new SqlDatabase(connectionString));

        services.AddScoped<IPlayerProfileRepository, PlayerProfileRepository>();
        services.AddScoped<IPlayerProfileService, PlayerProfileService>();
        services.AddScoped<IValidator<UserProfileRequestDto>, UserProfileValidator>();


        return services;
    }
}