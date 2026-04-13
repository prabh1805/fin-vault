using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Queries.GetLoansByUserId;

public class GetLoansByUserIdQueryHandler(ILoanDbContext db)
    : IRequestHandler<GetLoansByUserIdQuery, List<LoanApplicationDto>>
{
    public async Task<List<LoanApplicationDto>> Handle(GetLoansByUserIdQuery request, CancellationToken cancellationToken)
    {
        var loans = await db.LoanApplications
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.AppliedAt)
            .ToListAsync(cancellationToken);

        return loans.Select(ApplyForLoanCommandHandler.MapToDto).ToList();
    }
}
