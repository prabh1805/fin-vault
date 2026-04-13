using System.Text.Json;
using System.Text.Json.Serialization;
using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinVault.Report.Infrastructure.Services;

public class LoanServiceClient(HttpClient httpClient, ILogger<LoanServiceClient> logger) : ILoanServiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<LoanPortfolioDto> GetLoanPortfolioAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching loan portfolio from Loan service");

        var response = await httpClient.GetAsync("api/loans", cancellationToken);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var loans = JsonSerializer.Deserialize<List<LoanResponse>>(json, JsonOptions) ?? [];

        var totalDisbursed = loans.Where(l => l.Status == "Disbursed").Sum(l => l.Amount);
        var activeLoans = loans.Count(l => l.Status == "Disbursed" || l.Status == "Approved");
        var npaCount = 0;
        var collectionsDue = loans
            .Where(l => l.Status == "Disbursed" || l.Status == "Approved")
            .Sum(l => l.MonthlyEmi ?? 0);

        return new LoanPortfolioDto(totalDisbursed, activeLoans, npaCount, collectionsDue);
    }

    private record LoanResponse(Guid Id, Guid AccountId, decimal Amount, decimal InterestRate, decimal? MonthlyEmi, string Status);
}
