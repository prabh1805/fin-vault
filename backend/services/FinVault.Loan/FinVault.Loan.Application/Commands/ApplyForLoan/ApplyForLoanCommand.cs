using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Domain.Enums;
using MediatR;

namespace FinVault.Loan.Application.Commands.ApplyForLoan;

public record ApplyForLoanCommand(
    Guid UserId,
    Guid AccountId,
    LoanType LoanType,
    decimal Amount,
    int TenureMonths) : IRequest<LoanApplicationDto>;
