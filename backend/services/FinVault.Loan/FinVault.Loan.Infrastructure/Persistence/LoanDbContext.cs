using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Entities;
using FinVault.Loan.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Infrastructure.Persistence;

public class LoanDbContext(DbContextOptions<LoanDbContext> options)
    : DbContext(options), ILoanDbContext
{
    public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();
    public DbSet<LoanSchedule> LoanSchedules => Set<LoanSchedule>();
    public DbSet<EmiPayment> EmiPayments => Set<EmiPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LoanApplication>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => l.UserId);
            e.HasIndex(l => l.AccountId);
            e.Property(l => l.Amount).HasPrecision(18, 2);
            e.Property(l => l.InterestRate).HasPrecision(5, 2);
            e.Property(l => l.MonthlyEmi).HasPrecision(18, 2);
            e.Property(l => l.LoanType).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.Notes).HasMaxLength(1000);
        });

        modelBuilder.Entity<LoanSchedule>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasIndex(s => s.LoanApplicationId);
            e.Property(s => s.PrincipalAmount).HasPrecision(18, 2);
            e.Property(s => s.InterestAmount).HasPrecision(18, 2);
            e.Property(s => s.TotalAmount).HasPrecision(18, 2);
            e.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(s => s.LoanApplication)
                .WithMany(l => l.Schedules)
                .HasForeignKey(s => s.LoanApplicationId);
        });

        modelBuilder.Entity<EmiPayment>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => p.LoanScheduleId);
            e.Property(p => p.AmountPaid).HasPrecision(18, 2);
            e.HasOne(p => p.LoanSchedule)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.LoanScheduleId);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var customerUserId = Guid.Parse("b1c2d3e4-f5a6-7890-abcd-ef1234567890");
        var customerAccountId = Guid.Parse("c2d3e4f5-a6b7-8901-bcde-f12345678901");

        modelBuilder.Entity<LoanApplication>().HasData(new LoanApplication
        {
            Id = Guid.Parse("d3e4f5a6-b7c8-9012-cdef-123456789012"),
            UserId = customerUserId,
            AccountId = customerAccountId,
            LoanType = LoanType.Personal,
            Amount = 50000m,
            InterestRate = 12.0m,
            TenureMonths = 24,
            Status = LoanStatus.Pending,
            AppliedAt = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc)
        });
    }
}
