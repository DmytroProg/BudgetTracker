namespace BudgetTracker.Domain.Budgets;

public interface IBudgetRepository
{
    Task<Budget[]> GetAllByOwnerIdAsync(Guid budgetOwnerId, CancellationToken cancellationToken = default);
    ValueTask<Budget?> GetByIdAsync(Guid budgetId, CancellationToken cancellationToken = default);

    Task<bool> IsBudgetNameUniqueForOwner(Guid budgetOwnerId, 
                                          Guid budgetId,
                                          BudgetName budgetName,
                                          CancellationToken cancellationToken = default);

    void Add(Budget budget);
    void Update(Budget budget);
    void Remove(Budget budget);
}