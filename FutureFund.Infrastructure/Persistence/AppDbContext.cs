using FutureFund.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FutureFund.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<FinancialProfile> FinancialProfiles => Set<FinancialProfile>();

    public DbSet<FinancialWorkspace> FinancialWorkspaces => Set<FinancialWorkspace>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Budget> Budgets => Set<Budget>();

    public DbSet<IncomeSource> IncomeSources => Set<IncomeSource>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
