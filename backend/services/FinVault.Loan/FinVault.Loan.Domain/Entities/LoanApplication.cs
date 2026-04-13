using FinVault.Loan.Domain.Enums;

namespace FinVault.Loan.Domain.Entities;

public class LoanApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid AccountId { get; set; }
    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TenureMonths { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Pending;
    public decimal? MonthlyEmi { get; set; }
    public string? Notes { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public DateTime? DisbursedAt { get; set; }

    public ICollection<LoanSchedule> Schedules { get; set; } = new List<LoanSchedule>();
}
