using FluentValidation;

namespace FinVault.Loan.Application.Commands.RecordEmiPayment;

public class RecordEmiPaymentCommandValidator : AbstractValidator<RecordEmiPaymentCommand>
{
    public RecordEmiPaymentCommandValidator()
    {
        RuleFor(x => x.LoanScheduleId).NotEmpty();
        RuleFor(x => x.AmountPaid).GreaterThan(0);
    }
}
