using MiniWallet.Users.Api;
using MiniWallet.Users.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOAuth2OpenApi(builder.Configuration);
}

builder.Services.AddUsersServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration, builder.Environment.IsDevelopment());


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
        options.SwaggerEndpoint("/openapi/v1.json", "MiniWallet Wallet API v1");

        options.OAuthClientId(
            app.Configuration["Authentication:Swagger:ClientId"]
                ?? throw new InvalidOperationException(
                    "Set Authentication:Swagger:ClientId."));

        options.OAuthUsePkce();
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("MiniWalletWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();