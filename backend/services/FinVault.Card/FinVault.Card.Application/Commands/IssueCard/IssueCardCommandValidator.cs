using FluentValidation;

namespace FinVault.Card.Application.Commands.IssueCard;

public class IssueCardCommandValidator : AbstractValidator<IssueCardCommand>
{
    public IssueCardCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.CardType).IsInEnum();
        RuleFor(x => x.DailySpendingLimit).GreaterThan(0);
    }
}
