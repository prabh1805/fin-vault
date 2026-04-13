using FluentValidation;

namespace FinVault.Account.Application.Commands.UpdateAccountStatus;

public class UpdateAccountStatusCommandValidator : AbstractValidator<UpdateAccountStatusCommand>
{
    public UpdateAccountStatusCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.NewStatus).IsInEnum();
    }
}
