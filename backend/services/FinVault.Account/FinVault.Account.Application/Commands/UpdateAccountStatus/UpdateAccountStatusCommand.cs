using FinVault.Account.Application.DTOs;
using FinVault.Account.Domain.Enums;
using MediatR;

namespace FinVault.Account.Application.Commands.UpdateAccountStatus;

public record UpdateAccountStatusCommand(
    Guid AccountId,
    AccountStatus NewStatus) : IRequest<AccountDto>;
