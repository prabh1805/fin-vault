using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Application.Queries.GetEmailLogsByUserId;

public class GetEmailLogsByUserIdQueryHandler(INotificationDbContext db)
    : IRequestHandler<GetEmailLogsByUserIdQuery, List<EmailLogDto>>
{
    public async Task<List<EmailLogDto>> Handle(GetEmailLogsByUserIdQuery request, CancellationToken cancellationToken)
    {
        return await db.EmailLogs
            .Where(e => e.UserId == request.UserId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new EmailLogDto(
                e.Id, e.UserId, e.ToEmail,
                e.Subject, e.Body, e.Status,
                e.CreatedAt, e.SentAt))
            .ToListAsync(cancellationToken);
    }
}
