using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Entities;
using FinVault.Loan.Domain.Enums;
using MediatR;

namespace FinVault.Loan.Application.Commands.ApplyForLoan;

public class ApplyForLoanCommandHandler(ILoanDbContext db)
    : IRequestHandler<ApplyForLoanCommand, LoanApplicationDto>
{
    public async Task<LoanApplicationDto> Handle(ApplyForLoanCommand request, CancellationToken cancellationToken)
    {
        var interestRate = request.LoanType switch
        {
            LoanType.Personal => 12.0m,
            LoanType.Home => 8.5m,
            LoanType.Auto => 9.5m,
            LoanType.Education => 7.0m,
            _ => 12.0m
        };

        var loan = new LoanApplication
        {
            UserId = request.UserId,
            AccountId = request.AccountId,
            LoanType = request.LoanType,
            Amount = request.Amount,
            InterestRate = interestRate,
            TenureMonths = request.TenureMonths,
            Status = LoanStatus.Pending
        };

        db.LoanApplications.Add(loan);
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(loan);
    }

    internal static LoanApplicationDto MapToDto(LoanApplication l) =>
        new(l.Id, l.UserId, l.AccountId, l.LoanType, l.Amount, l.InterestRate,
            l.TenureMonths, l.Status, l.MonthlyEmi, l.Notes, l.AppliedAt,
            l.ReviewedAt, l.DisbursedAt);
}
