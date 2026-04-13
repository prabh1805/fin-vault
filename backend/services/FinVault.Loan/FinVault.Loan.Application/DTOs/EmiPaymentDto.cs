namespace FinVault.Loan.Application.DTOs;

public record EmiPaymentDto(
    Guid Id,
    Guid LoanScheduleId,
    decimal AmountPaid,
    DateTime PaidAt,
    Guid? TransactionId);
