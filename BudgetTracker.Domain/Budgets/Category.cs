using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Shared;

namespace BudgetTracker.Domain.Budgets;

public sealed class Category : Entity
{
    public Category(Guid id,
                    Guid? budgetId,
                    CategoryTitle title,
                    Icon icon) : base(id)
    {
        BudgetId = budgetId;
        Title = title;
        Icon = icon;
    }
    
    private Category(){}

    public Guid? BudgetId { get; private set; }
    public CategoryTitle Title { get; private set; }
    public Icon Icon { get; private set; }
}