using FinVault.Card.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Interfaces;

public interface ICardDbContext
{
    DbSet<Domain.Entities.Card> Cards { get; }
    DbSet<CardTransaction> CardTransactions { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
