using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.API.Controllers.Budgets;

public sealed record CreateBudgetRequest(
    Guid BudgetOwnerId,
    string BudgetName,
    decimal StartAmount,
    string Currency,
    BudgetType Type);