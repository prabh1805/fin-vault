using FinVault.Transaction.Application.Interfaces;
using FinVault.Transaction.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Infrastructure.Persistence;

public class TransactionDbContext(DbContextOptions<TransactionDbContext> options)
    : DbContext(options), ITransactionDbContext
{
    public DbSet<Domain.Entities.Transaction> Transactions => Set<Domain.Entities.Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.IdempotencyKey).IsUnique();
            e.HasIndex(t => t.AccountId);
            e.HasIndex(t => t.CreatedAt);
            e.Property(t => t.Amount).HasPrecision(18, 2);
            e.Property(t => t.Currency).HasMaxLength(10);
            e.Property(t => t.Description).HasMaxLength(500);
            e.Property(t => t.IdempotencyKey).HasMaxLength(200);
            e.Property(t => t.ReferenceNumber).HasMaxLength(50);
            e.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<LedgerEntry>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => l.AccountId);
            e.HasIndex(l => l.TransactionId);
            e.Property(l => l.Amount).HasPrecision(18, 2);
            e.Property(l => l.BalanceAfter).HasPrecision(18, 2);
            e.Property(l => l.EntryType).HasConversion<string>().HasMaxLength(10);
            e.HasOne(l => l.Transaction)
                .WithMany(t => t.LedgerEntries)
                .HasForeignKey(l => l.TransactionId);
        });
    }
}
