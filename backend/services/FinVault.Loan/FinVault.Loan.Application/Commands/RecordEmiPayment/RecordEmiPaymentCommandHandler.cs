using FinVault.Loan.Application.DTOs;
using FinVault.Loan.Application.Interfaces;
using FinVault.Loan.Domain.Entities;
using FinVault.Loan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Loan.Application.Commands.RecordEmiPayment;

public class RecordEmiPaymentCommandHandler(ILoanDbContext db)
    : IRequestHandler<RecordEmiPaymentCommand, EmiPaymentDto>
{
    public async Task<EmiPaymentDto> Handle(RecordEmiPaymentCommand request, CancellationToken cancellationToken)
    {
        var schedule = await db.LoanSchedules.FirstOrDefaultAsync(x => x.Id == request.LoanScheduleId, cancellationToken)
            ?? throw new KeyNotFoundException("Loan schedule entry not found.");

        if (schedule.Status == ScheduleStatus.Paid)
            throw new InvalidOperationException("This installment has already been paid.");

        var payment = new EmiPayment
        {
            LoanScheduleId = request.LoanScheduleId,
            AmountPaid = request.AmountPaid,
            TransactionId = request.TransactionId
        };

        db.EmiPayments.Add(payment);
        schedule.Status = ScheduleStatus.Paid;

        await db.SaveChangesAsync(cancellationToken);

        return new EmiPaymentDto(payment.Id, payment.LoanScheduleId, payment.AmountPaid, payment.PaidAt, payment.TransactionId);
    }
}
