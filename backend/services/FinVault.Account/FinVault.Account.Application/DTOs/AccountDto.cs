using FinVault.Account.Domain.Enums;

namespace FinVault.Account.Application.DTOs;

public record AccountDto(
    Guid Id,
    Guid UserId,
    string AccountNumber,
    AccountType AccountType,
    decimal Balance,
    AccountStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
