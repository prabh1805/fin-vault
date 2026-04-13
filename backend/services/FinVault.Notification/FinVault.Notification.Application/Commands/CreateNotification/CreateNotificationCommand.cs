using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Commands.CreateNotification;

public record CreateNotificationCommand(
    Guid UserId,
    string Title,
    string Message,
    string Type) : IRequest<NotificationDto>;
