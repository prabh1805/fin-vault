using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Queries.GetAllLoans;

public class GetAllLoansQueryHandler(ILoanDbContext db)
    : IRequestHandler<GetAllLoansQuery, List<LoanApplicationDto>>
{
    public async Task<List<LoanApplicationDto>> Handle(GetAllLoansQuery request, CancellationToken cancellationToken)
    {
        var query = db.LoanApplications.AsQueryable();

        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);

        var loans = await query.OrderByDescending(x => x.AppliedAt).ToListAsync(cancellationToken);
        return loans.Select(ApplyForLoanCommandHandler.MapToDto).ToList();
    }
}
