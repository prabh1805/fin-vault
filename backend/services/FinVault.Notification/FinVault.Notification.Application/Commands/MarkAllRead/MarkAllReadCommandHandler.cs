using FinVault.Notification.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Application.Commands.MarkAllRead;

public class MarkAllReadCommandHandler(INotificationDbContext db)
    : IRequestHandler<MarkAllReadCommand, int>
{
    public async Task<int> Handle(MarkAllReadCommand request, CancellationToken cancellationToken)
    {
        var unread = await db.Notifications
            .Where(n => n.UserId == request.UserId && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in unread)
            notification.IsRead = true;

        await db.SaveChangesAsync(cancellationToken);
        return unread.Count;
    }
}
