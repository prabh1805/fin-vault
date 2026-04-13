using FinVault.Account.Application.DTOs;
using FinVault.Account.Application.Interfaces;
using FinVault.Account.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Account.Application.Commands.SubmitKycDocument;

public class SubmitKycDocumentCommandHandler(IAccountDbContext db)
    : IRequestHandler<SubmitKycDocumentCommand, KycDocumentDto>
{
    public async Task<KycDocumentDto> Handle(SubmitKycDocumentCommand request, CancellationToken cancellationToken)
    {
        var accountExists = await db.Accounts.AnyAsync(a => a.Id == request.AccountId, cancellationToken);
        if (!accountExists)
            throw new KeyNotFoundException("Account not found.");

        var doc = new KycDocument
        {
            AccountId = request.AccountId,
            DocumentType = request.DocumentType,
            DocumentUrl = request.DocumentUrl
        };

        db.KycDocuments.Add(doc);
        await db.SaveChangesAsync(cancellationToken);

        return new KycDocumentDto(
            doc.Id, doc.AccountId, doc.DocumentType,
            doc.DocumentUrl, doc.Status, doc.SubmittedAt, doc.ReviewedAt);
    }
}
