namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class Transaction : BaseEntity
{
    public Guid WorkspaceId { get; private set; }

    public Guid AccountId { get; private set; }

    public Guid? CategoryId { get; private set; }

    public decimal Amount { get; private set; }

    public TransactionType Type { get; private set; }

    public DateTime OccurredOn { get; private set; }

    public string? Notes { get; private set; }

    public FinancialWorkspace Workspace { get; private set; } = null!;
    public Account Account { get; private set; } = null!;
    public Category? Category { get; private set; }
}
