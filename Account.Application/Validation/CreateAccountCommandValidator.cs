using Account.Application.Commands.CreateAccount;
using FluentValidation;

namespace Account.Application.Validation
{
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.AccountNumber)
                .NotEmpty().WithMessage("Account number is required");
            RuleFor(x => x.AccountType)
                .IsInEnum().WithMessage("Account type is invalid");
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User id is not empty");
        }
    }
}
