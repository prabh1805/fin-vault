using System.Text;
using System.Text.Json;
using FinVault.Loan.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinVault.Loan.Infrastructure.Services;

public class TransactionServiceClient(HttpClient httpClient, ILogger<TransactionServiceClient> logger) : ITransactionServiceClient
{
    public async Task<Guid?> CreditDisbursementAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default)
    {
        try
        {
            var payload = new
            {
                AccountId = accountId,
                Type = 0,
                Amount = amount,
                Description = description,
                IdempotencyKey = $"LOAN-DISBURSE-{Guid.NewGuid():N}"
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("api/transactions", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("id", out var idProp))
                return Guid.Parse(idProp.GetString()!);

            return null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to credit disbursement for account {AccountId}", accountId);
            throw new InvalidOperationException("Failed to process loan disbursement transaction.", ex);
        }
    }
}
