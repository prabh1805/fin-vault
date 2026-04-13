using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Domain.Enums;
using MediatR;

namespace FinVault.Loan.Application.Commands.ReviewLoan;

public record ReviewLoanCommand(
    Guid LoanApplicationId,
    LoanStatus Status,
    string? Notes) : IRequest<LoanApplicationDto>;
