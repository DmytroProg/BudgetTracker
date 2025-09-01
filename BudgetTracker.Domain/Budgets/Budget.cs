using BudgetTracker.Domain.Abstractions;
using BudgetTracker.Domain.Budgets.Events;
using BudgetTracker.Domain.Shared;
using BudgetTracker.Domain.Users;

namespace BudgetTracker.Domain.Budgets;

public sealed class Budget : Entity
{
    public const int MaxMembersCount = 4;
    public const int MaxCategoriesCount = 20;
    public const int MaxBudgetsCountPerOwner = 5;
    public const int MaxNameLength = 120;
    public const decimal MaxBudgetAmount = 9_999_999m;
    
    private readonly List<User> _budgetMembers = new();
    private readonly List<Category> _categories = new();
    
    public Budget(Guid id,
                  Guid budgetOwnerId,
                  BudgetName name,
                  Money budgetAmount,
                  BudgetType budgetType) : base(id)
    {
        BudgetOwnerId = budgetOwnerId;
        Name = name;
        BudgetType = budgetType;
        BudgetAmount = budgetAmount;
    }

    private Budget() { }
    
    public Guid BudgetOwnerId { get; private set; }
    public BudgetName Name { get; private set; }
    public Money BudgetAmount { get; private set; }
    public BudgetType BudgetType { get; private set; }
    
    public IReadOnlyList<User> BudgetMembers => _budgetMembers.ToList();
    public IReadOnlyList<Category> Categories => _categories.ToList();
    public Currency Currency => BudgetAmount.Currency;

    public static Budget Create(Guid budgetOwnerId,
                                BudgetName name,
                                Money budgetAmount,
                                BudgetType budgetType)
    {
        var budget = new Budget(Guid.NewGuid(),
                                budgetOwnerId,
                                name,
                                budgetAmount,
                                budgetType);
        
        budget.RaiseDomainEvent(new BudgetCreatedDomainEvent(budget.Id));

        return budget;
    }
    
    public void Update(BudgetName name, Money amount, BudgetType type)
    {
        Name = name;
        BudgetAmount = amount;
        BudgetType = type;
    }

    public Result AddBudgetMember(User member)
    {
        if (_budgetMembers.Count == MaxMembersCount)
        {
            return Result.Failure(BudgetErrors.MembersOverflow);
        }

        if (BudgetType == BudgetType.Private)
        {
            return Result.Failure(BudgetErrors.LocalBudget);
        }

        if (BudgetOwnerId == member.Id || _budgetMembers.Any(u => u.Id == member.Id))
        {
            return Result.Failure(BudgetErrors.AlreadyAddedMember);
        }
        
        _budgetMembers.Add(member);
        
        RaiseDomainEvent(new MemberAddedDomainEvent(member.Id, Id));
        
        return Result.Success();
    }

    public Result RemoveBudgetMember(User member)
    {
        if (BudgetOwnerId == member.Id)
        {
            return Result.Failure(BudgetErrors.RemoveOwner);
        }

        if (_budgetMembers.All(u => u.Id != member.Id))
        {
            return Result.Failure(BudgetErrors.MemberNotFound);
        }

        if (_budgetMembers.Count == 1)
        {
            return Result.Failure(BudgetErrors.SingleMember);
        }
        
        _budgetMembers.Remove(member);
        
        RaiseDomainEvent(new MemberRemovedDomainEvent(member.Id, Id));
        
        return Result.Success();
    }

    public Result<Category> CreateCategoryForBudget(CategoryTitle title,
                                                    Icon icon)
    {
        if (_categories.Count == MaxCategoriesCount)
        {
            return Result.Failure<Category>(BudgetErrors.CategoriesOverflow);
        }

        var category = new Category(Guid.NewGuid(),
                                    Id,
                                    title,
                                    icon);

        return category;
    }

    public Result RemoveCategory(Category category)
    {
        if (_categories.All(c => c.Id != category.Id))
        {
            return Result.Failure(BudgetErrors.CategoryNotFound);
        }

        _categories.Remove(category);

        return Result.Success();
    }
}