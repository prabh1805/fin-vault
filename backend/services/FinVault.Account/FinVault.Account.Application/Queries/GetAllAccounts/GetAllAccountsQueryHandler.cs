using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Queries.GetAllAccounts;

public class GetAllAccountsQueryHandler(IAccountDbContext db)
    : IRequestHandler<GetAllAccountsQuery, List<AccountDto>>
{
    public async Task<List<AccountDto>> Handle(GetAllAccountsQuery request, CancellationToken cancellationToken)
    {
        return await db.Accounts
            .Select(a => new AccountDto(
                a.Id, a.UserId, a.AccountNumber,
                a.AccountType, a.Balance, a.Status,
                a.CreatedAt, a.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}
