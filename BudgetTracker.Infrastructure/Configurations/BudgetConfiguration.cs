using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetTracker.Infrastructure.Configurations;

internal sealed class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("Budgets");
        
        builder.HasKey(budget => budget.Id);

        builder.Property(budget => budget.Name)
            .HasMaxLength(120)
            .HasConversion(name => name.Value, value => new BudgetName(value));
        
        builder.OwnsOne(budget => budget.BudgetAmount, priceBuilder =>
        {
            priceBuilder.Property(money => money.Currency)
                .HasConversion(currency => currency.Code, code => Currency.FromCode(code));
        });
        
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(budget => budget.BudgetOwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.BudgetMembers)
            .WithMany();
    }
}