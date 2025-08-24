using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Budgets.Events;

public record BudgetCreatedDomainEvent(Guid BudgetId) : IDomainEvent;