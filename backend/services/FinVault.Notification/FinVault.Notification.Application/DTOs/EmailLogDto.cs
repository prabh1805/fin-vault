using FinVault.Notification.Domain.Enums;

namespace FinVault.Notification.Application.DTOs;

public record EmailLogDto(
    Guid Id,
    Guid UserId,
    string ToEmail,
    string Subject,
    string Body,
    EmailStatus Status,
    DateTime CreatedAt,
    DateTime? SentAt);
