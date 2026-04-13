using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Queries.GetPendingLoans;

public record GetPendingLoansQuery : IRequest<List<LoanApplicationDto>>;
