namespace FinVault.Loan.Application.Interfaces;

public interface ITransactionServiceClient
{
    Task<Guid?> CreditDisbursementAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default);
}
