using BudgetTracker.Application.Abstractions.Messaging;

namespace BudgetTracker.Application.Budgets.RemoveBudget;

public sealed record RemoveBudgetCommand(Guid BudgetId) : ICommand;