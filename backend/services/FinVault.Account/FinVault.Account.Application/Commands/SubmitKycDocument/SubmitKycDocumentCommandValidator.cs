using FluentValidation;

namespace FinVault.Account.Application.Commands.SubmitKycDocument;

public class SubmitKycDocumentCommandValidator : AbstractValidator<SubmitKycDocumentCommand>
{
    public SubmitKycDocumentCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DocumentUrl).NotEmpty().MaximumLength(500);
    }
}
