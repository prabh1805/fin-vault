using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Commands.MarkNotificationRead;

public record MarkNotificationReadCommand(Guid NotificationId) : IRequest<NotificationDto>;
