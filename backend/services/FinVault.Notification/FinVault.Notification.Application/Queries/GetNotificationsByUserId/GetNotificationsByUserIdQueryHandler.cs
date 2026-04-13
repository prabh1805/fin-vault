using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Application.Queries.GetNotificationsByUserId;

public class GetNotificationsByUserIdQueryHandler(INotificationDbContext db)
    : IRequestHandler<GetNotificationsByUserIdQuery, List<NotificationDto>>
{
    public async Task<List<NotificationDto>> Handle(GetNotificationsByUserIdQuery request, CancellationToken cancellationToken)
    {
        return await db.Notifications
            .Where(n => n.UserId == request.UserId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(
                n.Id, n.UserId, n.Title,
                n.Message, n.Type, n.IsRead,
                n.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
