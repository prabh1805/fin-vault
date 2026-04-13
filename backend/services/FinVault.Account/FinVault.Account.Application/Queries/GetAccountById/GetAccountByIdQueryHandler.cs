using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Queries.GetAccountById;

public class GetAccountByIdQueryHandler(IAccountDbContext db)
    : IRequestHandler<GetAccountByIdQuery, AccountDto>
{
    public async Task<AccountDto> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken)
            ?? throw new KeyNotFoundException("Account not found.");

        return new AccountDto(
            account.Id, account.UserId, account.AccountNumber,
            account.AccountType, account.Balance, account.Status,
            account.CreatedAt, account.UpdatedAt);
    }
}
