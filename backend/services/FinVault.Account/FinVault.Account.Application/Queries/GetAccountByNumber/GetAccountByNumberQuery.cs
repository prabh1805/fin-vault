using FinVault.Account.Application.DTOs;
using MediatR;

namespace FinVault.Account.Application.Queries.GetAccountByNumber;

public record GetAccountByNumberQuery(string AccountNumber) : IRequest<AccountDto>;
