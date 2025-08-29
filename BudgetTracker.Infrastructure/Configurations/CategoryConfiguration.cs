using BudgetTracker.Domain.Budgets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetTracker.Infrastructure.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Title)
            .HasMaxLength(80)
            .HasConversion(title => title.Value, value => new CategoryTitle(value));

        builder.OwnsOne(category => category.Icon);
        
        builder.HasOne<Budget>()
            .WithMany()
            .HasForeignKey(category => category.BudgetId);
    }
}