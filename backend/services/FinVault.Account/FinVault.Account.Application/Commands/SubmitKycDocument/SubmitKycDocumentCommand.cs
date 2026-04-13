using FinVault.Account.Application.DTOs;
using MediatR;

namespace FinVault.Account.Application.Commands.SubmitKycDocument;

public record SubmitKycDocumentCommand(
    Guid AccountId,
    string DocumentType,
    string DocumentUrl) : IRequest<KycDocumentDto>;
