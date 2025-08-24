using BudgetTracker.Domain.Abstractions;

namespace BudgetTracker.Domain.Transactions.Events;

public record TransactionAddedDomainEvent(Guid TransactionId) : IDomainEvent;