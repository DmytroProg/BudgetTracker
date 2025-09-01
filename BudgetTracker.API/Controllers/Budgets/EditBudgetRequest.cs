using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.API.Controllers.Budgets;

public sealed record EditBudgetRequest(
    Guid BudgetId,
    string BudgetName,
    decimal Amount,
    BudgetType Type);