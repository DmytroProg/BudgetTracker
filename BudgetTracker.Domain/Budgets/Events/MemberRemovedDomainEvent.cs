using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Budgets.Events;

public record MemberRemovedDomainEvent(Guid MemberId, Guid BudgetId) : IDomainEvent;