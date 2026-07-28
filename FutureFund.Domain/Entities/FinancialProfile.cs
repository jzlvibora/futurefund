namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class FinancialProfile : BaseEntity
{
    public Guid UserId { get; private set; }

    public Currency Currency { get; private set; }

    public PayFrequency DefaultPayFrequency { get; private set; }

    public BudgetMethod DefaultBudgetMethod { get; private set; }

    public int FiscalYearStartMonth { get; private set; }

    public User User { get; private set; } = null!;
}