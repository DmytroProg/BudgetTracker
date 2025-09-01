namespace BudgetTracker.Application.Budgets.GetBudgetsByOwnerId;

public class MemberResponse
{
    public Guid Id { get; init; }
    public string? UserIconPath { get; init; }
    public string? UserIconColor { get; init; }
}