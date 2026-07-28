namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class Budget : BaseEntity
{
    public Guid WorkspaceId { get; private set; }

    public Guid CategoryId { get; private set; }

    public decimal PlannedAmount { get; private set; }

    public BudgetPeriod Period { get; private set; }

    public FinancialWorkspace Workspace { get; private set; } = null!;

    public Category Category { get; private set; } = null!;
}