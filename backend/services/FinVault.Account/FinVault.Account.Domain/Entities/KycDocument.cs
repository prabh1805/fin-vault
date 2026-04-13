using FinVault.Account.Domain.Enums;

namespace FinVault.Account.Domain.Entities;

public class KycDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentUrl { get; set; } = string.Empty;
    public KycStatus Status { get; set; } = KycStatus.Pending;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    public Account Account { get; set; } = null!;
}
