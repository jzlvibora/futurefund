namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class IncomeSource : BaseEntity
{
    public Guid WorkspaceId { get; private set; }

    public string Name { get; private set; } = null!;

    public decimal Amount { get; private set; }

    public PayFrequency Frequency { get; private set; }

    public bool IsActive { get; private set; }

    public FinancialWorkspace Workspace { get; private set; } = null!;
}