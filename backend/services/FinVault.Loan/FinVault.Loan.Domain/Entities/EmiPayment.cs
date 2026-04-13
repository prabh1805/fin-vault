namespace FinVault.Loan.Domain.Entities;

public class EmiPayment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LoanScheduleId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public Guid? TransactionId { get; set; }

    public LoanSchedule LoanSchedule { get; set; } = null!;
}
