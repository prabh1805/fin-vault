using FinVault.Account.Application.DTOs;
using MediatR;

namespace FinVault.Account.Application.Queries.GetAllAccounts;

public record GetAllAccountsQuery : IRequest<List<AccountDto>>;
