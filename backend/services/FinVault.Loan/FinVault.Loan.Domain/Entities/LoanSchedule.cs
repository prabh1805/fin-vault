using FinVault.Loan.Domain.Enums;

namespace FinVault.Loan.Domain.Entities;

public class LoanSchedule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LoanApplicationId { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime DueDate { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public ScheduleStatus Status { get; set; } = ScheduleStatus.Pending;

    public LoanApplication LoanApplication { get; set; } = null!;
    public ICollection<EmiPayment> Payments { get; set; } = new List<EmiPayment>();
}
