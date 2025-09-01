namespace BudgetTracker.Domain.Users;

public interface IUserRepository
{
    ValueTask<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}