using BudgetTracker.Domain.Budgets;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Infrastructure.Repositories;

internal sealed class BudgetRepository : Repository<Budget>, IBudgetRepository
{
    public BudgetRepository(BudgetTrackerContext context) : base(context)
    {
    }
    
    public Task<Budget[]> GetAllByOwnerIdAsync(Guid budgetOwnerId, CancellationToken cancellationToken = default)
    {
        return Context.Set<Budget>()
            .AsNoTracking()
            .Where(b => b.BudgetOwnerId == budgetOwnerId)
            .ToArrayAsync(cancellationToken);
    }

    public Task<bool> IsBudgetNameUniqueForOwner(Guid budgetOwnerId, 
                                                 Guid budgetId,
                                                 BudgetName budgetName,
                                                 CancellationToken cancellationToken = default)
    {
        return Context.Set<Budget>()
            .Where(b => b.BudgetOwnerId == budgetOwnerId && b.Id != budgetId)
            .AllAsync(b => !b.Name.Equals(budgetName), cancellationToken);
    }

}