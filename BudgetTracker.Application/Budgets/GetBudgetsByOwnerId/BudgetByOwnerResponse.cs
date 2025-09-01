using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.Application.Budgets.GetBudgetsByOwnerId;

public class BudgetByOwnerResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public BudgetType BudgetType { get; init; }
    public required IEnumerable<MemberResponse> Members { get; init; }
}