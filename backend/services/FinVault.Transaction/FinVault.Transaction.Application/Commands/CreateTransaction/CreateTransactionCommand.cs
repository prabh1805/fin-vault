using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Domain.Enums;
using MediatR;

namespace FinVault.Transaction.Application.Commands.CreateTransaction;

public record CreateTransactionCommand(
    Guid AccountId,
    TransactionType Type,
    decimal Amount,
    string Description,
    string IdempotencyKey,
    Guid? DestinationAccountId) : IRequest<TransactionDto>;
