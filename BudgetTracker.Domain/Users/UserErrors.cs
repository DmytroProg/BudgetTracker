using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Users;

public static class UserErrors
{
    public static Error NotFound => new(
        "User.Found",
        "The user with the specified identifier was not found");
}