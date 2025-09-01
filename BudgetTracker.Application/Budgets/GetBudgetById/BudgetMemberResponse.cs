namespace BudgetTracker.Application.Budgets.GetBudgetById;

public class BudgetMemberResponse
{
    public Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public string? UserIconPath { get; init; }
    public string? UserIconColor { get; init; }
}