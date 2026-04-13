using FinVault.Transaction.Domain.Enums;

namespace FinVault.Transaction.Application.DTOs;

public record TransactionDto(
    Guid Id,
    Guid AccountId,
    TransactionType Type,
    decimal Amount,
    string Currency,
    string Description,
    TransactionStatus Status,
    string IdempotencyKey,
    string ReferenceNumber,
    Guid? DestinationAccountId,
    DateTime CreatedAt,
    DateTime? CompletedAt);
