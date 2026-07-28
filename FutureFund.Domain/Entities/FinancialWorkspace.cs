namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class FinancialWorkspace : BaseEntity
{
    public Guid UserId { get; private set; }

    public string Name { get; private set; } = null!;

    public WorkspaceType WorkspaceType { get; private set; }

    public string? Description { get; private set; }

    public Guid? SourceWorkspaceId { get; private set; }

    public DateTime? ClonedAt { get; private set; }

    public User User { get; private set; } = null!;
    public FinancialWorkspace? SourceWorkspace { get; private set; }
    public ICollection<FinancialWorkspace> DerivedWorkspaces { get; private set; } = new List<FinancialWorkspace>();

    public ICollection<Account> Accounts { get; private set; } = new List<Account>();
    public ICollection<Category> Categories { get; private set; } = new List<Category>();
    public ICollection<IncomeSource> IncomeSources { get; private set; } = new List<IncomeSource>();
    public ICollection<Budget> Budgets { get; private set; } = new List<Budget>();
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();
}
