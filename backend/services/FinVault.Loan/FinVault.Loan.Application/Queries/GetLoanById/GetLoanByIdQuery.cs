using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Queries.GetLoanById;

public record GetLoanByIdQuery(Guid Id) : IRequest<LoanApplicationDto>;
