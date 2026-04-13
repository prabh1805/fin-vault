using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Commands.UpdateKycStatus;

public class UpdateKycStatusCommandHandler(IAccountDbContext db)
    : IRequestHandler<UpdateKycStatusCommand, KycDocumentDto>
{
    public async Task<KycDocumentDto> Handle(UpdateKycStatusCommand request, CancellationToken cancellationToken)
    {
        var doc = await db.KycDocuments.FirstOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken)
            ?? throw new KeyNotFoundException("KYC document not found.");

        doc.Status = request.NewStatus;
        doc.ReviewedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return new KycDocumentDto(
            doc.Id, doc.AccountId, doc.DocumentType,
            doc.DocumentUrl, doc.Status, doc.SubmittedAt, doc.ReviewedAt);
    }
}
