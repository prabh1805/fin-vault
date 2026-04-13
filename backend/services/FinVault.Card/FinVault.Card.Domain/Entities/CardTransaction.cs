using FinVault.Card.Domain.Enums;

namespace FinVault.Card.Domain.Entities;

public class CardTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CardId { get; set; }
    public decimal Amount { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public CardTransactionStatus Status { get; set; } = CardTransactionStatus.Approved;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Card Card { get; set; } = null!;
}
