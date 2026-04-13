using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;

namespace FinVault.Account.Application.Commands.CreateAccount;

public class CreateAccountCommandHandler(IAccountDbContext db, IEventPublisher events)
    : IRequestHandler<CreateAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = new Domain.Entities.Account
        {
            UserId = request.UserId,
            AccountNumber = Domain.Entities.Account.GenerateAccountNumber(),
            AccountType = request.AccountType,
            Balance = request.InitialBalance
        };

        db.Accounts.Add(account);
        await db.SaveChangesAsync(cancellationToken);

        await events.PublishAsync("account.created", new
        {
            account.Id,
            account.UserId,
            account.AccountNumber,
            AccountType = account.AccountType.ToString(),
            account.Balance,
            account.CreatedAt
        }, cancellationToken);

        return new AccountDto(
            account.Id, account.UserId, account.AccountNumber,
            account.AccountType, account.Balance, account.Status,
            account.CreatedAt, account.UpdatedAt);
    }
}
