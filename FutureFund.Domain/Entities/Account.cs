namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class Account : BaseEntity
{
    public Guid WorkspaceId { get; private set; }

    public string Name { get; private set; } = null!;

    public AccountType Type { get; private set; }

    public decimal OpeningBalance { get; private set; }

    public bool IsArchived { get; private set; }

    public FinancialWorkspace Workspace { get; private set; } = null!;

    public ICollection<Transaction> Transactions { get; private set; }
        = new List<Transaction>();
}