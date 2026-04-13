using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Queries.GetLoanSchedule;

public class GetLoanScheduleQueryHandler(ILoanDbContext db)
    : IRequestHandler<GetLoanScheduleQuery, List<LoanScheduleDto>>
{
    public async Task<List<LoanScheduleDto>> Handle(GetLoanScheduleQuery request, CancellationToken cancellationToken)
    {
        var schedules = await db.LoanSchedules
            .Where(x => x.LoanApplicationId == request.LoanApplicationId)
            .OrderBy(x => x.InstallmentNumber)
            .ToListAsync(cancellationToken);

        return schedules.Select(s => new LoanScheduleDto(
            s.Id, s.LoanApplicationId, s.InstallmentNumber, s.DueDate,
            s.PrincipalAmount, s.InterestAmount, s.TotalAmount, s.Status)).ToList();
    }
}
