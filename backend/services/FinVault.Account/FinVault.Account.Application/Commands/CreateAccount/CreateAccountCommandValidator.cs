using FluentValidation;

namespace FinVault.Account.Application.Commands.CreateAccount;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.AccountType).IsInEnum();
        RuleFor(x => x.InitialBalance).GreaterThanOrEqualTo(0);
    }
}
