using FinVault.Card.Domain.Enums;

namespace FinVault.Card.Application.DTOs;

public record CardTransactionDto(
    Guid Id,
    Guid CardId,
    decimal Amount,
    string MerchantName,
    CardTransactionStatus Status,
    DateTime CreatedAt);
