using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Commands.DisburseLoan;

public class DisburseLoanCommandHandler(ILoanDbContext db, IEventPublisher events, ITransactionServiceClient transactionClient)
    : IRequestHandler<DisburseLoanCommand, LoanApplicationDto>
{
    public async Task<LoanApplicationDto> Handle(DisburseLoanCommand request, CancellationToken cancellationToken)
    {
        var loan = await db.LoanApplications.FirstOrDefaultAsync(x => x.Id == request.LoanApplicationId, cancellationToken)
            ?? throw new KeyNotFoundException("Loan application not found.");

        if (loan.Status != LoanStatus.Approved)
            throw new InvalidOperationException("Only approved loans can be disbursed.");

        await transactionClient.CreditDisbursementAsync(
            loan.AccountId,
            loan.Amount,
            $"Loan disbursement for {loan.LoanType} loan {loan.Id}",
            cancellationToken);

        loan.Status = LoanStatus.Disbursed;
        loan.DisbursedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        await events.PublishAsync("loan.status.changed", new
        {
            loan.Id,
            loan.UserId,
            loan.AccountId,
            Status = loan.Status.ToString(),
            loan.Amount,
            loan.DisbursedAt
        }, cancellationToken);

        return ApplyForLoanCommandHandler.MapToDto(loan);
    }
}
