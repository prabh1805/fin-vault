using FinVault.Report.Application.DTOs;

namespace FinVault.Report.Application.Interfaces;

public interface ITransactionServiceClient
{
    Task<TransactionReportDto> GetTransactionReportAsync(DateTime? dateFrom, DateTime? dateTo, CancellationToken cancellationToken = default);
}
