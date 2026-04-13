using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Queries.GetLoansByUserId;

public record GetLoansByUserIdQuery(Guid UserId) : IRequest<List<LoanApplicationDto>>;
