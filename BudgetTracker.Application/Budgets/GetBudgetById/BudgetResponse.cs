using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.Application.Budgets.GetBudgetById;

public class BudgetResponse
{
    public Guid Id { get; init; }
    public Guid BudgetOwnerId { get; init; }
    public required string Name { get; init; }
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public BudgetType BudgetType { get; init; }
    public required IEnumerable<BudgetMemberResponse> Members { get; init; }
}