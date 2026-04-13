using FluentValidation;

namespace FinVault.Card.Application.Commands.UpdateSpendingLimit;

public class UpdateSpendingLimitCommandValidator : AbstractValidator<UpdateSpendingLimitCommand>
{
    public UpdateSpendingLimitCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.NewLimit).GreaterThan(0);
    }
}
