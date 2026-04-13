using MediatR;

namespace FinVault.Transaction.Application.Queries.GetAccountBalance;

public record GetAccountBalanceQuery(Guid AccountId) : IRequest<decimal>;
