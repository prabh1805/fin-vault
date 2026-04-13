using FluentValidation;

namespace FinVault.Account.Application.Commands.UpdateKycStatus;

public class UpdateKycStatusCommandValidator : AbstractValidator<UpdateKycStatusCommand>
{
    public UpdateKycStatusCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.NewStatus).IsInEnum();
    }
}
