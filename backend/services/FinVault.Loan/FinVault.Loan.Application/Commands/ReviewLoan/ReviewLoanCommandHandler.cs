using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Entities;
using FinVault.Loan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Commands.ReviewLoan;

public class ReviewLoanCommandHandler(ILoanDbContext db, IEventPublisher events)
    : IRequestHandler<ReviewLoanCommand, LoanApplicationDto>
{
    public async Task<LoanApplicationDto> Handle(ReviewLoanCommand request, CancellationToken cancellationToken)
    {
        var loan = await db.LoanApplications.FirstOrDefaultAsync(x => x.Id == request.LoanApplicationId, cancellationToken)
            ?? throw new KeyNotFoundException("Loan application not found.");

        if (loan.Status != LoanStatus.Pending && loan.Status != LoanStatus.UnderReview)
            throw new InvalidOperationException("Loan can only be reviewed when Pending or UnderReview.");

        if (request.Status != LoanStatus.Approved && request.Status != LoanStatus.Rejected)
            throw new InvalidOperationException("Review status must be Approved or Rejected.");

        loan.Status = request.Status;
        loan.Notes = request.Notes;
        loan.ReviewedAt = DateTime.UtcNow;

        if (request.Status == LoanStatus.Approved)
        {
            loan.MonthlyEmi = CalculateEmi(loan.Amount, loan.InterestRate, loan.TenureMonths);
            GenerateSchedule(loan);
        }

        await db.SaveChangesAsync(cancellationToken);

        await events.PublishAsync("loan.status.changed", new
        {
            loan.Id,
            loan.UserId,
            loan.AccountId,
            Status = loan.Status.ToString(),
            loan.Amount,
            loan.MonthlyEmi,
            loan.ReviewedAt
        }, cancellationToken);

        return ApplyForLoanCommandHandler.MapToDto(loan);
    }

    private static decimal CalculateEmi(decimal principal, decimal annualRate, int tenureMonths)
    {
        var monthlyRate = annualRate / 12 / 100;
        var r = (double)monthlyRate;
        var n = tenureMonths;
        var emi = (double)principal * r * Math.Pow(1 + r, n) / (Math.Pow(1 + r, n) - 1);
        return Math.Round((decimal)emi, 2);
    }

    private void GenerateSchedule(LoanApplication loan)
    {
        var balance = loan.Amount;
        var monthlyRate = loan.InterestRate / 12 / 100;
        var emi = loan.MonthlyEmi!.Value;

        for (var i = 1; i <= loan.TenureMonths; i++)
        {
            var interest = Math.Round(balance * monthlyRate, 2);
            var principal = Math.Round(emi - interest, 2);
            if (i == loan.TenureMonths)
                principal = balance;

            var schedule = new LoanSchedule
            {
                LoanApplicationId = loan.Id,
                InstallmentNumber = i,
                DueDate = loan.AppliedAt.AddMonths(i),
                PrincipalAmount = principal,
                InterestAmount = interest,
                TotalAmount = principal + interest,
                Status = ScheduleStatus.Pending
            };

            db.LoanSchedules.Add(schedule);
            balance -= principal;
        }
    }
}
