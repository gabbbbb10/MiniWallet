using System.Globalization;
using FluentValidation;
using MiniWallet.Dto.Wallet;

namespace MiniWallet.Wallet.Api.Validation;

public sealed class SubmitTransactionValidator : AbstractValidator<SubmitTransactionRequest>
{
    public SubmitTransactionValidator()
    {
        RuleFor(request => request.type)
            .Must(type =>
                string.Equals(type, "BET", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(type, "WIN", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Transaction type must be BET or WIN.");

        RuleFor(request => request.currency)
            .Must(currency => currency?.Trim().ToUpperInvariant() is "USD" or "EUR" or "BTC")
            .WithMessage("Currency must be USD, EUR, or BTC.")
            .When(request =>
                string.Equals(request.type, "BET", StringComparison.OrdinalIgnoreCase));

        RuleFor(request => request.amount)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Stake amount is required.")
            .Must(amount => long.TryParse(
                amount,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var value) && value > 0)
            .WithMessage("Stake must be a positive whole number in minor units.");
    }
}