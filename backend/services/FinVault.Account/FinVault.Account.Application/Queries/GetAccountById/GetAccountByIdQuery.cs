using FinVault.Account.Application.DTOs;
using MediatR;

namespace FinVault.Account.Application.Queries.GetAccountById;

public record GetAccountByIdQuery(Guid AccountId) : IRequest<AccountDto>;
