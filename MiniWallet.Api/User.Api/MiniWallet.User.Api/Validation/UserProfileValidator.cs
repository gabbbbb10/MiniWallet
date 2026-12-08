using FluentValidation;
using MiniWallet.Dto.Users;

public sealed class UserProfileValidator : AbstractValidator<UserProfileRequestDto>
{
    public UserProfileValidator()
    {
        RuleFor(request => request.displayName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Display name is required.")
            .Must(name => name?.Trim().Length <= 100)
            .WithMessage("Display name must be 100 characters or fewer.")
            .OverridePropertyName("displayName");
    }
}