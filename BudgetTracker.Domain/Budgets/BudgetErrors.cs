using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Budgets;

public static class BudgetErrors
{
    public static Error BudgetNotFound => new(
        "Budget.BudgetNotFound",
        "The budget cannot be found");

    public static Error CannotCreateBudget => new(
        "Budget.CannotCreateBudget",
        "The budget cannot be created due to an error");
    
    public static Error CannotEditBudget => new(
        "Budget.CannotEditBudget",
        "The budget cannot be edited due to an error");
    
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
    
    public static Error NameAlreadyTaken => new(
        "Budget.NameAlreadyTaken",
        "The budget with this name already exists for the owner");
    
    public static Error BudgetsPerOwnerOverflow => new(
        "Budget.BudgetsPerOwnerOverflow",
        "The budget owner has already a maximum number of budgets");

    public static Error NegativeAmount => new(
        "Budget.NegativeAmount",
        "The budget amount must not be negative");
    
    public static Error AmountExceedLimit => new(
        "Budget.AmountExceedLimit",
        $"The budget amount cannot exceed {Budget.MaxBudgetAmount} of currency");
    
    public static Error NameExceedMaxLength => new(
        "Budget.NameExceedMaxLength",
        $"The budget name cannot be longer than {Budget.MaxNameLength} characters");
}