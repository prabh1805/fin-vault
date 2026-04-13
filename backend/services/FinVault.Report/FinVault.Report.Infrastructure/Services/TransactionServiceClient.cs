using System.Text.Json;
using System.Text.Json.Serialization;
using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinVault.Report.Infrastructure.Services;

public class TransactionServiceClient(HttpClient httpClient, ILogger<TransactionServiceClient> logger) : ITransactionServiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<TransactionReportDto> GetTransactionReportAsync(DateTime? dateFrom, DateTime? dateTo, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching transaction report");

        try
        {
            var accountsResponse = await httpClient.GetAsync(
                "http://localhost:5002/api/accounts", cancellationToken);

            if (!accountsResponse.IsSuccessStatusCode)
                return new TransactionReportDto(0, 0, new Dictionary<string, decimal>());

            var accountsJson = await accountsResponse.Content.ReadAsStringAsync(cancellationToken);
            var accounts = JsonSerializer.Deserialize<List<AccountRef>>(accountsJson, JsonOptions) ?? [];

            var allTransactions = new List<TransactionResponse>();
            foreach (var account in accounts)
            {
                try
                {
                    var url = $"api/transactions/account/{account.Id}?pageSize=1000";
                    if (dateFrom.HasValue) url += $"&dateFrom={dateFrom.Value:yyyy-MM-dd}";
                    if (dateTo.HasValue) url += $"&dateTo={dateTo.Value:yyyy-MM-dd}";

                    var response = await httpClient.GetAsync(url, cancellationToken);
                    if (!response.IsSuccessStatusCode) continue;

                    var json = await response.Content.ReadAsStringAsync(cancellationToken);
                    var result = JsonSerializer.Deserialize<PaginatedResponse>(json, JsonOptions);
                    if (result?.Items != null)
                        allTransactions.AddRange(result.Items);
                }
                catch { }
            }

            var totalVolume = allTransactions.Count;
            var totalValue = allTransactions.Sum(t => t.Amount);
            var breakdownByType = allTransactions
                .GroupBy(t => t.Type)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

            return new TransactionReportDto(totalVolume, totalValue, breakdownByType);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to fetch transaction report");
            return new TransactionReportDto(0, 0, new Dictionary<string, decimal>());
        }
    }

    private record AccountRef(Guid Id);
    private record TransactionResponse(Guid Id, string Type, decimal Amount);
    private record PaginatedResponse(List<TransactionResponse> Items, int TotalCount);
}
