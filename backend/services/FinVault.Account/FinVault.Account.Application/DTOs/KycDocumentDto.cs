using FinVault.Account.Domain.Enums;

namespace FinVault.Account.Application.DTOs;

public record KycDocumentDto(
    Guid Id,
    Guid AccountId,
    string DocumentType,
    string DocumentUrl,
    KycStatus Status,
    DateTime SubmittedAt,
    DateTime? ReviewedAt);
