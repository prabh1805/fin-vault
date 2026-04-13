using FinVault.Card.Application.Interfaces;
using FinVault.Card.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Infrastructure.Persistence;

public class CardDbContext(DbContextOptions<CardDbContext> options)
    : DbContext(options), ICardDbContext
{
    public DbSet<Domain.Entities.Card> Cards => Set<Domain.Entities.Card>();
    public DbSet<CardTransaction> CardTransactions => Set<CardTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Card>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.AccountId);
            e.HasIndex(c => c.UserId);
            e.HasIndex(c => c.CardNumber).IsUnique();
            e.Property(c => c.CardNumber).HasMaxLength(64);
            e.Property(c => c.MaskedNumber).HasMaxLength(16);
            e.Property(c => c.CardType).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.DailySpendingLimit).HasPrecision(18, 2);
            e.Property(c => c.CreditLimit).HasPrecision(18, 2);
        });

        modelBuilder.Entity<CardTransaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.CardId);
            e.Property(t => t.Amount).HasPrecision(18, 2);
            e.Property(t => t.MerchantName).HasMaxLength(200);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(t => t.Card)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CardId);
        });
    }
}
