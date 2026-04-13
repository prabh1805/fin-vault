using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinVault.Report.Infrastructure.Services;

public class AccountServiceClient(HttpClient httpClient, ILogger<AccountServiceClient> logger) : IAccountServiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<AccountSummaryDto> GetAccountSummaryAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching account summary from Account service");

        var response = await httpClient.GetAsync("api/accounts", cancellationToken);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var accounts = JsonSerializer.Deserialize<List<AccountResponse>>(json, JsonOptions) ?? [];

        var totalAccounts = accounts.Count;
        var accountsByType = accounts
            .GroupBy(a => a.AccountType)
            .ToDictionary(g => g.Key, g => g.Count());

        var kycPendingCount = accounts.Count(a => string.Equals(a.Status, "Pending", StringComparison.OrdinalIgnoreCase));

        return new AccountSummaryDto(totalAccounts, accountsByType, kycPendingCount);
    }

    private record AccountResponse(Guid Id, Guid UserId, string AccountNumber, string AccountType, decimal Balance, string Status);
}
