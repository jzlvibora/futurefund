using FutureFund.Domain.Entities;
using FutureFund.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FutureFund.Infrastructure.Persistence.Configurations;

public class FinancialProfileConfiguration : IEntityTypeConfiguration<FinancialProfile>
{
    public void Configure(EntityTypeBuilder<FinancialProfile> builder)
    {
        builder.ToTable("FinancialProfiles");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(3)
            .HasDefaultValue(Currency.PHP);

        builder.Property(x => x.DefaultPayFrequency)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(x => x.DefaultBudgetMethod)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(x => x.FiscalYearStartMonth)
            .IsRequired()
            .HasDefaultValue(1);

        builder.HasOne(x => x.User)
            .WithOne(x => x.Profile)
            .HasForeignKey<FinancialProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
