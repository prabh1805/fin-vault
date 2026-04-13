using FluentValidation;

namespace FinVault.Notification.Application.Commands.MarkAllRead;

public class MarkAllReadCommandValidator : AbstractValidator<MarkAllReadCommand>
{
    public MarkAllReadCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
