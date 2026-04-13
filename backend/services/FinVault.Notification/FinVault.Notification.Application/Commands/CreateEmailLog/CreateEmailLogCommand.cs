using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Commands.CreateEmailLog;

public record CreateEmailLogCommand(
    Guid UserId,
    string ToEmail,
    string Subject,
    string Body) : IRequest<EmailLogDto>;
