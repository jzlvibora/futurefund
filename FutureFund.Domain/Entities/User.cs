namespace FutureFund.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    public FinancialProfile Profile { get; private set; } = null!;
    public ICollection<FinancialWorkspace> Workspaces { get; private set; } = new List<FinancialWorkspace>();
}
