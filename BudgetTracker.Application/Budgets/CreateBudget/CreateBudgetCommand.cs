using BudgetTracker.Application.Abstractions.Messaging;
using BudgetTracker.Domain.Budgets;

namespace BudgetTracker.Application.Budgets.CreateBudget;

public sealed record CreateBudgetCommand(
    Guid BudgetOwnerId,
    string Name,
    decimal StartAmount,
    string CurrencyCode,
    BudgetType Type) : ICommand<Guid>;