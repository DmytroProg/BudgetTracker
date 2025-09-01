using BudgetTracker.Application.Abstractions.Messaging;

namespace BudgetTracker.Application.Budgets.GetBudgetById;

public record GetBudgetByIdQuery(Guid BudgetId) : IQuery<BudgetResponse?>;