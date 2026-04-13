using FinVault.Account.Application.DTOs;
using MediatR;

namespace FinVault.Account.Application.Queries.GetAccountsByUserId;

public record GetAccountsByUserIdQuery(Guid UserId) : IRequest<List<AccountDto>>;
