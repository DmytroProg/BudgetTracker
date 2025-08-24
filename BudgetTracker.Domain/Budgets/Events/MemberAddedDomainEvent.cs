using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Budgets.Events;

public record MemberAddedDomainEvent(Guid MemberId, Guid BudgetId) : IDomainEvent;