using FinVault.Notification.Application.Interfaces;
using FinVault.Notification.Domain.Entities;
using FinVault.Notification.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Notification.Infrastructure.Persistence;

public class NotificationDbContext(DbContextOptions<NotificationDbContext> options)
    : DbContext(options), INotificationDbContext
{
    public DbSet<Domain.Entities.Notification> Notifications => Set<Domain.Entities.Notification>();
    public DbSet<EmailLog> EmailLogs => Set<EmailLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Notification>(e =>
        {
            e.HasKey(n => n.Id);
            e.HasIndex(n => n.UserId);
            e.Property(n => n.Title).HasMaxLength(200);
            e.Property(n => n.Message).HasMaxLength(2000);
            e.Property(n => n.Type).HasMaxLength(100);
        });

        modelBuilder.Entity<EmailLog>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => l.UserId);
            e.Property(l => l.ToEmail).HasMaxLength(256);
            e.Property(l => l.Subject).HasMaxLength(500);
            e.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}
