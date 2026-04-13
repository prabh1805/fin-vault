using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using MediatR;

namespace FinVault.Notification.Application.Commands.MarkNotificationRead;

public class MarkNotificationReadCommandHandler(INotificationDbContext db)
    : IRequestHandler<MarkNotificationReadCommand, NotificationDto>
{
    public async Task<NotificationDto> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await db.Notifications.FindAsync([request.NotificationId], cancellationToken)
            ?? throw new KeyNotFoundException($"Notification {request.NotificationId} not found.");

        notification.IsRead = true;
        await db.SaveChangesAsync(cancellationToken);

        return new NotificationDto(
            notification.Id, notification.UserId, notification.Title,
            notification.Message, notification.Type, notification.IsRead,
            notification.CreatedAt);
    }
}
