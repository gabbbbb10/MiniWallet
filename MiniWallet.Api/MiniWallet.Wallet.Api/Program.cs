using MiniWallet.Wallet.Api.Extensions;
using MiniWallet.Wallet.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddKeycloakOpenApi(builder.Configuration);

builder.Services.AddWalletServices(builder.Configuration);

builder.Services.AddKeycloakAuthentication(
    builder.Configuration,
    builder.Environment.IsDevelopment());

builder.Services.AddCors(options =>
{
    options.AddPolicy("MiniWalletWeb", policy =>
    {
        policy.WithOrigins("https://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MiniWallet Users API v1");
        options.OAuthClientId("mini-wallet-swagger");
        options.OAuthUsePkce();
        options.OAuthScopes("openid");
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("MiniWalletWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
