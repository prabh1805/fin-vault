using FinVault.Account.Application.DTOs;
using FinVault.Account.Domain.Enums;
using MediatR;

namespace FinVault.Account.Application.Commands.UpdateKycStatus;

public record UpdateKycStatusCommand(
    Guid DocumentId,
    KycStatus NewStatus) : IRequest<KycDocumentDto>;
