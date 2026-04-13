using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Queries.GetLoanById;

public class GetLoanByIdQueryHandler(ILoanDbContext db)
    : IRequestHandler<GetLoanByIdQuery, LoanApplicationDto>
{
    public async Task<LoanApplicationDto> Handle(GetLoanByIdQuery request, CancellationToken cancellationToken)
    {
        var loan = await db.LoanApplications.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Loan application not found.");

        return ApplyForLoanCommandHandler.MapToDto(loan);
    }
}
