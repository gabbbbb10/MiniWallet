
using FluentValidation;
using MiniWallet.Dto.Wallet;
using MiniWallet.Utilities.SqlServer;
using MiniWallet.Wallet.Api.Validation;
using MiniWallet.Wallet.BLL;
using MiniWallet.Wallet.BLL.Interface;
using MiniWallet.Wallet.DAL.Interface;
using MiniWallet.Wallet.DAL.SQL;

namespace MiniWallet.Wallet.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("WalletDb")
            ?? throw new InvalidOperationException("Connection string 'WalletDb' is missing.");

        var usersBaseUrl = configuration["Users:BaseUrl"]
            ?? throw new InvalidOperationException("Set Users:BaseUrl.");

        services.AddHttpClient("UsersApi", client =>
        {
            var baseUrl = configuration["UsersApi:BaseUrl"]
                ?? throw new InvalidOperationException("Set UsersApi:BaseUrl.");

            client.BaseAddress = new Uri(baseUrl);
        });

        services.AddSingleton(new SqlDatabase(connectionString));

        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IValidator<SubmitTransactionRequest>, SubmitTransactionValidator>();
        services.AddScoped<IValidator<GetTransactionHistoryDto>, GetTransactionHistoryValidator>();

        return services;
    }
}