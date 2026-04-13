using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Application.Queries.GetUnreadCount;

public class GetUnreadCountQueryHandler(INotificationDbContext db)
    : IRequestHandler<GetUnreadCountQuery, UnreadCountDto>
{
    public async Task<UnreadCountDto> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
    {
        var count = await db.Notifications
            .CountAsync(n => n.UserId == request.UserId && !n.IsRead, cancellationToken);

        return new UnreadCountDto(count);
    }
}
