using Account.Application.Commands.DeactivateAccount;
using FluentValidation;

namespace Account.Application.Validation;

public class DeactivateAccountCommandValidator : AbstractValidator<DeactivateAccountCommand>
{
    public DeactivateAccountCommandValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage("Account id is required");
    }
}
