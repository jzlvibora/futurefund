using FutureFund.Domain.Entities;
using FutureFund.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FutureFund.Infrastructure.Persistence.Configurations;

public class FinancialWorkspaceConfiguration : IEntityTypeConfiguration<FinancialWorkspace>
{
    public void Configure(EntityTypeBuilder<FinancialWorkspace> builder)
    {
        builder.ToTable("FinancialWorkspaces");

        builder.HasKey(fw => fw.Id);

        builder.Property(fw => fw.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(fw => fw.Description)
            .HasMaxLength(500);

        builder.Property(fw => fw.WorkspaceType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(fw => fw.ClonedAt)
            .IsRequired(false);

        builder.Property(fw => fw.CreatedAt)
            .IsRequired();

        builder.Property(fw => fw.UpdatedAt)
            .IsRequired();

        builder.HasOne(fw => fw.User)
            .WithMany(u => u.Workspaces)
            .HasForeignKey(fw => fw.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fw => fw.SourceWorkspace)
            .WithMany(fw => fw.DerivedWorkspaces)
            .HasForeignKey(fw => fw.SourceWorkspaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(fw => fw.Accounts)
            .WithOne(a => a.Workspace)
            .HasForeignKey(a => a.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(fw => fw.Categories)
            .WithOne(c => c.Workspace)
            .HasForeignKey(c => c.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(fw => fw.IncomeSources)
            .WithOne(ins => ins.Workspace)
            .HasForeignKey(ins => ins.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(fw => fw.Budgets)
            .WithOne(b => b.Workspace)
            .HasForeignKey(b => b.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(fw => fw.Transactions)
            .WithOne(t => t.Workspace)
            .HasForeignKey(t => t.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(fw => new { fw.UserId, fw.WorkspaceType });
    }
}
