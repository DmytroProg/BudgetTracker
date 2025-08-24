using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Users.Events;

public record UserCreatedDomainEvent(Guid UserId) : IDomainEvent;