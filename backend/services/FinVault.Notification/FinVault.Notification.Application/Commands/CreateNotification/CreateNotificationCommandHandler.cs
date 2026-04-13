using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using MediatR;

namespace FinVault.Notification.Application.Commands.CreateNotification;

public class CreateNotificationCommandHandler(INotificationDbContext db)
    : IRequestHandler<CreateNotificationCommand, NotificationDto>
{
    public async Task<NotificationDto> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = new Domain.Entities.Notification
        {
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Type = request.Type
        };

        db.Notifications.Add(notification);
        await db.SaveChangesAsync(cancellationToken);

        return new NotificationDto(
            notification.Id, notification.UserId, notification.Title,
            notification.Message, notification.Type, notification.IsRead,
            notification.CreatedAt);
    }
}
