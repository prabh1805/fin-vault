using FinVault.Loan.Application.DTOs;
using MediatR;

namespace FinVault.Loan.Application.Commands.RecordEmiPayment;

public record RecordEmiPaymentCommand(
    Guid LoanScheduleId,
    decimal AmountPaid,
    Guid? TransactionId) : IRequest<EmiPaymentDto>;
