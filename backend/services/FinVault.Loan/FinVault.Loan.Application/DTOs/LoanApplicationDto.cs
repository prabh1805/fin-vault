using FinVault.Loan.Domain.Enums;

namespace FinVault.Loan.Application.DTOs;

public record LoanApplicationDto(
    Guid Id,
    Guid UserId,
    Guid AccountId,
    LoanType LoanType,
    decimal Amount,
    decimal InterestRate,
    int TenureMonths,
    LoanStatus Status,
    decimal? MonthlyEmi,
    string? Notes,
    DateTime AppliedAt,
    DateTime? ReviewedAt,
    DateTime? DisbursedAt);
