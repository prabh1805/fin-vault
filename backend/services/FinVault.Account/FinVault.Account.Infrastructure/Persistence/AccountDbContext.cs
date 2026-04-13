using FinVault.Account.Application.Interfaces;
using FinVault.Account.Domain.Entities;
using FinVault.Account.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Infrastructure.Persistence;

public class AccountDbContext(DbContextOptions<AccountDbContext> options)
    : DbContext(options), IAccountDbContext
{
    public DbSet<Domain.Entities.Account> Accounts => Set<Domain.Entities.Account>();
    public DbSet<KycDocument> KycDocuments => Set<KycDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.AccountNumber).IsUnique();
            e.HasIndex(a => a.UserId);
            e.Property(a => a.AccountNumber).HasMaxLength(20);
            e.Property(a => a.Balance).HasPrecision(18, 2);
            e.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<KycDocument>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.DocumentType).HasMaxLength(100);
            e.Property(d => d.DocumentUrl).HasMaxLength(500);
            e.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(d => d.Account)
                .WithMany(a => a.KycDocuments)
                .HasForeignKey(d => d.AccountId);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Account>().HasData(
            new Domain.Entities.Account
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                UserId = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                AccountNumber = "FV-1000-0001-0001",
                AccountType = AccountType.Savings,
                Balance = 5000.00m,
                Status = AccountStatus.Active,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}
