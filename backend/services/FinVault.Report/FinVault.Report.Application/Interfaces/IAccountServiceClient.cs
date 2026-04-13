using FinVault.Report.Application.DTOs;

namespace FinVault.Report.Application.Interfaces;

public interface IAccountServiceClient
{
    Task<AccountSummaryDto> GetAccountSummaryAsync(CancellationToken cancellationToken = default);
}
