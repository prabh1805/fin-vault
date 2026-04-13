using FinVault.Identity.Application.Interfaces;
using FinVault.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Identity.Infrastructure.Persistence;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options), IIdentityDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256);
            e.Property(u => u.FirstName).HasMaxLength(100);
            e.Property(u => u.LastName).HasMaxLength(100);
            e.Property(u => u.Role).HasMaxLength(50);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.Token).IsUnique();
            e.HasOne(t => t.User).WithMany(u => u.RefreshTokens).HasForeignKey(t => t.UserId);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Email = "admin@finvault.com",
                PasswordHash = "$2a$11$rUfV.oMiP0FHI.Mgf0iTjuNujYjQv8XLoHFnaXKISTU48OiMRjxeC",
                FirstName = "System",
                LastName = "Admin",
                Role = "Admin",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Email = "manager@finvault.com",
                PasswordHash = "$2a$11$MvCoqBzFQZm/vSRhe.YdO.0cWS6L8wHKtQJmou.jXqRhdFZI8fjwe",
                FirstName = "Bank",
                LastName = "Manager",
                Role = "BankManager",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Email = "teller@finvault.com",
                PasswordHash = "$2a$11$M8pEmL/lrVv4.RqajvlC6.zuJrVCc.RSt.fQTjAOeljphWDN/JsJe",
                FirstName = "Bank",
                LastName = "Teller",
                Role = "Teller",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                Email = "customer@finvault.com",
                PasswordHash = "$2a$11$fw5jJ7IacWE3/MqurDB6reaS.9KebRRxPfFtXcp0leXMviPHe3XQO",
                FirstName = "John",
                LastName = "Doe",
                Role = "Customer",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}
