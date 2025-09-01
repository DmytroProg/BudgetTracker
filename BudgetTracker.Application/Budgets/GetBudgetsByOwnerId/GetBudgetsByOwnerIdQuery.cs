using BudgetTracker.Application.Abstractions.Messaging;

namespace BudgetTracker.Application.Budgets.GetBudgetsByOwnerId;

public record GetBudgetsByOwnerIdQuery(Guid BudgetOwnerId) : IQuery<BudgetByOwnerResponse[]>;