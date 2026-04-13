using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Queries.GetPendingLoans;

public class GetPendingLoansQueryHandler(ILoanDbContext db)
    : IRequestHandler<GetPendingLoansQuery, List<LoanApplicationDto>>
{
    public async Task<List<LoanApplicationDto>> Handle(GetPendingLoansQuery request, CancellationToken cancellationToken)
    {
        var loans = await db.LoanApplications
            .Where(x => x.Status == LoanStatus.Pending)
            .OrderBy(x => x.AppliedAt)
            .ToListAsync(cancellationToken);

        return loans.Select(ApplyForLoanCommandHandler.MapToDto).ToList();
    }
}
