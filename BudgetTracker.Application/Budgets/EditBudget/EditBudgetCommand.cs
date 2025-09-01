using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.Application.Budgets.EditBudget;

public sealed record EditBudgetCommand(
    Guid BudgetId,
    string Name,
    decimal Amount,
    BudgetType Type) : ICommand;