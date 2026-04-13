using FinVault.Account.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Interfaces;

public interface IAccountDbContext
{
    DbSet<Domain.Entities.Account> Accounts { get; }
    DbSet<KycDocument> KycDocuments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
