using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Queries.GetLoanSchedule;

public record GetLoanScheduleQuery(Guid LoanApplicationId) : IRequest<List<LoanScheduleDto>>;
