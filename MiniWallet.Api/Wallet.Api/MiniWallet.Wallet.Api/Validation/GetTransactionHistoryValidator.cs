using FluentValidation;
using MiniWallet.Dto.Wallet;

namespace MiniWallet.Wallet.Api.Validation;

public sealed class GetTransactionHistoryValidator : AbstractValidator<GetTransactionHistoryDto>
{
    public GetTransactionHistoryValidator()
    {
        RuleFor(request => request.playerId)
            .GreaterThan(0)
            .WithMessage("Player ID must be greater than zero.");
    }
}