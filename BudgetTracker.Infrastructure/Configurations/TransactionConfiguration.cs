using BudgetTracker.Domain.Budgets;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Transactions;
using BudgetTracker.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetTracker.Infrastructure.Configurations;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Description)
            .HasMaxLength(400)
            .HasConversion(description => description.Value, value => new Description(value));
        
        builder.OwnsOne(transaction => transaction.Amount, priceBuilder =>
        {
            priceBuilder.Property(money => money.Currency)
                .HasConversion(currency => currency.Code, code => Currency.FromCode(code));
        });
        
        builder.HasOne<Budget>()
            .WithMany()
            .HasForeignKey(transaction => transaction.BudgetId);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(transaction => transaction.UserId);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(transaction => transaction.CategoryId);
    }
}