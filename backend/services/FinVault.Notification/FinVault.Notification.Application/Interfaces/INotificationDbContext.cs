using FinVault.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Application.Interfaces;

public interface INotificationDbContext
{
    DbSet<Domain.Entities.Notification> Notifications { get; }
    DbSet<EmailLog> EmailLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
