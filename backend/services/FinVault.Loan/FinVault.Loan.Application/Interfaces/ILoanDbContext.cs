using FinVault.Loan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Interfaces;

public interface ILoanDbContext
{
    DbSet<LoanApplication> LoanApplications { get; }
    DbSet<LoanSchedule> LoanSchedules { get; }
    DbSet<EmiPayment> EmiPayments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
