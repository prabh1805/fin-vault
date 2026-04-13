using System.Security.Cryptography;
using System.Text;
using FinVault.Card.Domain.Enums;

namespace FinVault.Card.Domain.Entities;

public class Card
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public Guid UserId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string MaskedNumber { get; set; } = string.Empty;
    public CardType CardType { get; set; } = CardType.Debit;
    public CardStatus Status { get; set; } = CardStatus.Active;
    public decimal DailySpendingLimit { get; set; }
    public decimal? CreditLimit { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CardTransaction> Transactions { get; set; } = new List<CardTransaction>();

    public static string GenerateCardNumber()
    {
        var rng = new Random();
        var digits = "4532";
        for (var i = 0; i < 12; i++)
            digits += rng.Next(0, 10).ToString();
        return digits;
    }

    public static string HashCardNumber(string cardNumber)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(cardNumber));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static string MaskCardNumber(string cardNumber)
    {
        return cardNumber[..6] + "XXXXXX" + cardNumber[^4..];
    }
}
