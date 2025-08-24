using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Budgets;

public static class BudgetErrors
{
    public static Error LocalBudget => new(
        "Budget.LocalBudget",
        "The member cannot be added to a local budget");
    
    public static Error RemoveOwner => new(
        "Budget.RemoveOwner",
        "The budget owner cannot be removed from the budget");
    
    public static Error MembersOverflow => new(
        "Budget.MembersOverflow",
        "The budget has already the maximum number of members");
    
    public static Error SingleMember => new(
        "Budget.SingleMember",
        "The budget must contain at least one member");
    
    public static Error AlreadyAddedMember => new(
        "Budget.AlreadyAddedMember",
        "The budget already contains this member");
    
    public static Error MemberNotFound => new(
        "Budget.MemberNotFound",
        "The member cannot be removed from the budget because they were not added");
    
    public static Error TypeCannotBePrivate => new(
        "Budget.MemberNotFound",
        "The budget type cannot be changed to 'Private' because it is shared with other members");
    
    public static Error CategoriesOverflow => new(
        "Budget.CategoriesOverflow",
        "The budget has already the maximum number of categories");
    
    public static Error CategoryNotFound => new(
        "Budget.CategoryNotFound",
        "The budget does not have such category");
}