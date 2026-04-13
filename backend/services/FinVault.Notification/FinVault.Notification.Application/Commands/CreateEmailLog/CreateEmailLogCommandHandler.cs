using FinVault.Notification.Application.DTOs;
using FinVault.Notification.Application.Interfaces;
using FinVault.Notification.Domain.Entities;
using MediatR;

namespace FinVault.Notification.Application.Commands.CreateEmailLog;

public class CreateEmailLogCommandHandler(INotificationDbContext db)
    : IRequestHandler<CreateEmailLogCommand, EmailLogDto>
{
    public async Task<EmailLogDto> Handle(CreateEmailLogCommand request, CancellationToken cancellationToken)
    {
        var emailLog = new EmailLog
        {
            UserId = request.UserId,
            ToEmail = request.ToEmail,
            Subject = request.Subject,
            Body = request.Body
        };

        db.EmailLogs.Add(emailLog);
        await db.SaveChangesAsync(cancellationToken);

        return new EmailLogDto(
            emailLog.Id, emailLog.UserId, emailLog.ToEmail,
            emailLog.Subject, emailLog.Body, emailLog.Status,
            emailLog.CreatedAt, emailLog.SentAt);
    }
}
