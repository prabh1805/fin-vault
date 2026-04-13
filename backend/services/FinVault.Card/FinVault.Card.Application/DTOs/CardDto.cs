using FinVault.Card.Domain.Enums;

namespace FinVault.Card.Application.DTOs;

public record CardDto(
    Guid Id,
    Guid AccountId,
    Guid UserId,
    string MaskedNumber,
    CardType CardType,
    CardStatus Status,
    decimal DailySpendingLimit,
    decimal? CreditLimit,
    DateTime ExpiryDate,
    DateTime IssuedAt);
