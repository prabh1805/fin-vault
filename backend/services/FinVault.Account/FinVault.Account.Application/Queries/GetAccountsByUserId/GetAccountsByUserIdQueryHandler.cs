using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Queries.GetAccountsByUserId;

public class GetAccountsByUserIdQueryHandler(IAccountDbContext db)
    : IRequestHandler<GetAccountsByUserIdQuery, List<AccountDto>>
{
    public async Task<List<AccountDto>> Handle(GetAccountsByUserIdQuery request, CancellationToken cancellationToken)
    {
        return await db.Accounts
            .Where(a => a.UserId == request.UserId)
            .Select(a => new AccountDto(
                a.Id, a.UserId, a.AccountNumber,
                a.AccountType, a.Balance, a.Status,
                a.CreatedAt, a.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}
