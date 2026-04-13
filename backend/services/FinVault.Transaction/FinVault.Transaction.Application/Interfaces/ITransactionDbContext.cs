using FinVault.Transaction.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Interfaces;

public interface ITransactionDbContext
{
    DbSet<Domain.Entities.Transaction> Transactions { get; }
    DbSet<LedgerEntry> LedgerEntries { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
