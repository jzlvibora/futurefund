namespace FutureFund.Domain.Entities;

using FutureFund.Domain.Enum;

public class Category : BaseEntity
{
    public Guid WorkspaceId { get; private set; }

    public string Name { get; private set; } = null!;

    public CategoryType Type { get; private set; }

    public Guid? ParentCategoryId { get; private set; }

    public FinancialWorkspace Workspace { get; private set; } = null!;
    public Category? ParentCategory { get; private set; }
    public ICollection<Category> Children { get; private set; } = new List<Category>();
}
