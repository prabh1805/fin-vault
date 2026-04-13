using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Domain.Enums;
using MediatR;

namespace FinVault.Loan.Application.Queries.GetAllLoans;

public record GetAllLoansQuery(LoanStatus? Status) : IRequest<List<LoanApplicationDto>>;
