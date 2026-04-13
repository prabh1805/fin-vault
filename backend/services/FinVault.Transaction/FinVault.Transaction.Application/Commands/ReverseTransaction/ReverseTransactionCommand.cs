using FinVault.Transaction.Application.DTOs;
using MediatR;

namespace FinVault.Transaction.Application.Commands.ReverseTransaction;

public record ReverseTransactionCommand(Guid TransactionId) : IRequest<TransactionDto>;
