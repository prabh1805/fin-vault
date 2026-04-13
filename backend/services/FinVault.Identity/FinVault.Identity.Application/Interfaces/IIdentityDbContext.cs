using FinVault.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Identity.Application.Interfaces;

public interface IIdentityDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
