using FinVault.Transaction.Application.DTOs;
using MediatR;

namespace FinVault.Transaction.Application.Queries.GetTransactionById;

public record GetTransactionByIdQuery(Guid Id) : IRequest<TransactionDto>;
