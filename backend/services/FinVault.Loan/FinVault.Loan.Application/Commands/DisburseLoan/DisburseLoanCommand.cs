using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Commands.DisburseLoan;

public record DisburseLoanCommand(Guid LoanApplicationId) : IRequest<LoanApplicationDto>;
