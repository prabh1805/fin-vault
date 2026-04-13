using FluentValidation;

namespace FinVault.Notification.Application.Commands.CreateEmailLog;

public class CreateEmailLogCommandValidator : AbstractValidator<CreateEmailLogCommand>
{
    public CreateEmailLogCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.ToEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Body).NotEmpty();
    }
}
