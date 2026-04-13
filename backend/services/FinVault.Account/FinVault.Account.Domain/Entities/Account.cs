using FinVault.Account.Domain.Enums;

namespace FinVault.Account.Domain.Entities;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public AccountType AccountType { get; set; } = AccountType.Savings;
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<KycDocument> KycDocuments { get; set; } = new List<KycDocument>();

    public static string GenerateAccountNumber()
    {
        var rng = new Random();
        var p1 = rng.Next(0, 10000).ToString("D4");
        var p2 = rng.Next(0, 10000).ToString("D4");
        var p3 = rng.Next(0, 10000).ToString("D4");
        return $"FV-{p1}-{p2}-{p3}";
    }
}
