using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Domain.Enums;
using MediatR;

namespace FinVault.Transaction.Application.Queries.GetTransactionsByAccountId;

public record GetTransactionsByAccountIdQuery(
    Guid AccountId,
    int Page,
    int PageSize,
    DateTime? DateFrom,
    DateTime? DateTo,
    TransactionType? Type,
    TransactionStatus? Status) : IRequest<PaginatedResult<TransactionDto>>;
