using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Application.Interfaces;
using FinVault.Transaction.Domain.Entities;
using FinVault.Transaction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Commands.ReverseTransaction;

public class ReverseTransactionCommandHandler(ITransactionDbContext db, IEventPublisher events, ICacheService cache)
    : IRequestHandler<ReverseTransactionCommand, TransactionDto>
{
    public async Task<TransactionDto> Handle(ReverseTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await db.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.TransactionId, cancellationToken)
            ?? throw new KeyNotFoundException("Transaction not found.");

        if (transaction.Status != TransactionStatus.Completed)
            throw new InvalidOperationException("Only completed transactions can be reversed.");

        transaction.Status = TransactionStatus.Reversed;

        var reversalEntry = new LedgerEntry
        {
            TransactionId = transaction.Id,
            AccountId = transaction.AccountId,
            EntryType = transaction.Type == TransactionType.Deposit ? EntryType.Debit : EntryType.Credit,
            Amount = transaction.Amount,
            BalanceAfter = await GetBalanceAfterReversal(transaction.AccountId, transaction.Amount, transaction.Type, cancellationToken)
        };
        db.LedgerEntries.Add(reversalEntry);

        if (transaction.DestinationAccountId.HasValue)
        {
            var destReversalEntry = new LedgerEntry
            {
                TransactionId = transaction.Id,
                AccountId = transaction.DestinationAccountId.Value,
                EntryType = EntryType.Debit,
                Amount = transaction.Amount,
                BalanceAfter = await GetBalanceAfterReversal(transaction.DestinationAccountId.Value, transaction.Amount, TransactionType.Deposit, cancellationToken)
            };
            db.LedgerEntries.Add(destReversalEntry);
        }

        await db.SaveChangesAsync(cancellationToken);

        await cache.RemoveAsync($"balance:{transaction.AccountId}", cancellationToken);
        if (transaction.DestinationAccountId.HasValue)
            await cache.RemoveAsync($"balance:{transaction.DestinationAccountId.Value}", cancellationToken);

        await events.PublishAsync("transaction.reversed", new
        {
            transaction.Id,
            transaction.AccountId,
            transaction.Amount,
            transaction.ReferenceNumber
        }, cancellationToken);

        return new TransactionDto(
            transaction.Id, transaction.AccountId, transaction.Type, transaction.Amount,
            transaction.Currency, transaction.Description, transaction.Status,
            transaction.IdempotencyKey, transaction.ReferenceNumber, transaction.DestinationAccountId,
            transaction.CreatedAt, transaction.CompletedAt);
    }

    private async Task<decimal> GetBalanceAfterReversal(Guid accountId, decimal amount, TransactionType originalType, CancellationToken cancellationToken)
    {
        var lastEntry = await db.LedgerEntries
            .Where(e => e.AccountId == accountId)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var currentBalance = lastEntry?.BalanceAfter ?? 0m;

        return originalType == TransactionType.Deposit
            ? currentBalance - amount
            : currentBalance + amount;
    }
}
