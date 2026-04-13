using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using FinVault.Account.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Commands.UpdateAccountStatus;

public class UpdateAccountStatusCommandHandler(IAccountDbContext db)
    : IRequestHandler<UpdateAccountStatusCommand, AccountDto>
{
    public async Task<AccountDto> Handle(UpdateAccountStatusCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken)
            ?? throw new KeyNotFoundException("Account not found.");

        if (account.Status == AccountStatus.Closed)
            throw new InvalidOperationException("Cannot change status of a closed account.");

        account.Status = request.NewStatus;
        account.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return new AccountDto(
            account.Id, account.UserId, account.AccountNumber,
            account.AccountType, account.Balance, account.Status,
            account.CreatedAt, account.UpdatedAt);
    }
}
