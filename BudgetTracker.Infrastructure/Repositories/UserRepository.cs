using BudgetTracker.Domain.Users;

namespace BudgetTracker.Infrastructure.Repositories;

internal sealed class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(BudgetTrackerContext context) : base(context)
    {
    }
}