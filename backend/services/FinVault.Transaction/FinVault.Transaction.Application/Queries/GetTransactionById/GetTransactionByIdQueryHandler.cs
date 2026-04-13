using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler(ITransactionDbContext db)
    : IRequestHandler<GetTransactionByIdQuery, TransactionDto>
{
    public async Task<TransactionDto> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var t = await db.Transactions.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Transaction not found.");

        return new TransactionDto(
            t.Id, t.AccountId, t.Type, t.Amount, t.Currency, t.Description,
            t.Status, t.IdempotencyKey, t.ReferenceNumber, t.DestinationAccountId,
            t.CreatedAt, t.CompletedAt);
    }
}
