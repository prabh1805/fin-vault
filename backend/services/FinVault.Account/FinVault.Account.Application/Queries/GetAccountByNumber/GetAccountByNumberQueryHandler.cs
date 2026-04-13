using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Queries.GetAccountByNumber;

public class GetAccountByNumberQueryHandler(IAccountDbContext db)
    : IRequestHandler<GetAccountByNumberQuery, AccountDto>
{
    public async Task<AccountDto> Handle(GetAccountByNumberQuery request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == request.AccountNumber, cancellationToken)
            ?? throw new KeyNotFoundException("Account not found.");

        return new AccountDto(
            account.Id, account.UserId, account.AccountNumber,
            account.AccountType, account.Balance, account.Status,
            account.CreatedAt, account.UpdatedAt);
    }
}
