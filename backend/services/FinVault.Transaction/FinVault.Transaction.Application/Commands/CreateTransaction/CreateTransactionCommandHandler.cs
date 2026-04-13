using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Application.Interfaces;
using FinVault.Transaction.Domain.Entities;
using FinVault.Transaction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Commands.CreateTransaction;

public class CreateTransactionCommandHandler(ITransactionDbContext db, IEventPublisher events, ICacheService cache)
    : IRequestHandler<CreateTransactionCommand, TransactionDto>
{
    public async Task<TransactionDto> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var existing = await db.Transactions
            .FirstOrDefaultAsync(t => t.IdempotencyKey == request.IdempotencyKey, cancellationToken);

        if (existing != null)
            return MapToDto(existing);

        var transaction = new Domain.Entities.Transaction
        {
            AccountId = request.AccountId,
            Type = request.Type,
            Amount = request.Amount,
            Description = request.Description,
            IdempotencyKey = request.IdempotencyKey,
            ReferenceNumber = Domain.Entities.Transaction.GenerateReferenceNumber(),
            DestinationAccountId = request.DestinationAccountId,
            Status = TransactionStatus.Completed,
            CompletedAt = DateTime.UtcNow
        };

        db.Transactions.Add(transaction);

        var debitEntry = new LedgerEntry
        {
            TransactionId = transaction.Id,
            AccountId = request.AccountId,
            EntryType = request.Type == TransactionType.Deposit ? EntryType.Credit : EntryType.Debit,
            Amount = request.Amount,
            BalanceAfter = await CalculateBalance(request.AccountId, request.Amount, request.Type, cancellationToken)
        };
        db.LedgerEntries.Add(debitEntry);

        if (request.DestinationAccountId.HasValue)
        {
            var creditEntry = new LedgerEntry
            {
                TransactionId = transaction.Id,
                AccountId = request.DestinationAccountId.Value,
                EntryType = EntryType.Credit,
                Amount = request.Amount,
                BalanceAfter = await CalculateBalance(request.DestinationAccountId.Value, request.Amount, TransactionType.Deposit, cancellationToken)
            };
            db.LedgerEntries.Add(creditEntry);
        }

        await db.SaveChangesAsync(cancellationToken);

        await cache.RemoveAsync($"balance:{request.AccountId}", cancellationToken);
        if (request.DestinationAccountId.HasValue)
            await cache.RemoveAsync($"balance:{request.DestinationAccountId.Value}", cancellationToken);

        await events.PublishAsync("transaction.completed", new
        {
            transaction.Id,
            transaction.AccountId,
            Type = transaction.Type.ToString(),
            transaction.Amount,
            transaction.Currency,
            Status = transaction.Status.ToString(),
            transaction.ReferenceNumber,
            transaction.CompletedAt
        }, cancellationToken);

        return MapToDto(transaction);
    }

    private async Task<decimal> CalculateBalance(Guid accountId, decimal amount, TransactionType type, CancellationToken cancellationToken)
    {
        var lastEntry = await db.LedgerEntries
            .Where(e => e.AccountId == accountId)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var currentBalance = lastEntry?.BalanceAfter ?? 0m;

        return type == TransactionType.Deposit
            ? currentBalance + amount
            : currentBalance - amount;
    }

    private static TransactionDto MapToDto(Domain.Entities.Transaction t) =>
        new(t.Id, t.AccountId, t.Type, t.Amount, t.Currency, t.Description,
            t.Status, t.IdempotencyKey, t.ReferenceNumber, t.DestinationAccountId,
            t.CreatedAt, t.CompletedAt);
}
