using FinVault.Loan.Domain.Enums;

namespace FinVault.Loan.Application.DTOs;

public record LoanScheduleDto(
    Guid Id,
    Guid LoanApplicationId,
    int InstallmentNumber,
    DateTime DueDate,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalAmount,
    ScheduleStatus Status);
