using FinVault.Account.Application.DTOs;
using FinVault.Account.Domain.Enums;
using MediatR;

namespace FinVault.Account.Application.Commands.CreateAccount;

public record CreateAccountCommand(
    Guid UserId,
    AccountType AccountType,
    decimal InitialBalance) : IRequest<AccountDto>;
