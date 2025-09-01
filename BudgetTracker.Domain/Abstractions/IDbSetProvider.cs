namespace BudgetTracker.Domain.Abstractions;

public interface IDbSetProvider
{
    public IQueryable<T> GetAll<T>() where T : class;
}