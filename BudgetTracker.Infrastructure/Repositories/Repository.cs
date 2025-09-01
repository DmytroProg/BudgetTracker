using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Infrastructure.Repositories;

internal abstract class Repository<T> where T : Entity
{
    protected readonly BudgetTrackerContext Context;

    public Repository(BudgetTrackerContext context)
    {
        Context = context;
    }

    public ValueTask<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => Context.Set<T>().FindAsync([id], cancellationToken);

    public void Add(T item) => Context.Add(item);

    public void Update(T item) => Context.Update(item);

    public void Remove(T item) => Context.Remove(item);
}