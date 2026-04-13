using FinVault.Transaction.Domain.Enums;

namespace FinVault.Transaction.Application.DTOs;

public record LedgerEntryDto(
    Guid Id,
    Guid TransactionId,
    Guid AccountId,
    EntryType EntryType,
    decimal Amount,
    decimal BalanceAfter,
    DateTime CreatedAt);
